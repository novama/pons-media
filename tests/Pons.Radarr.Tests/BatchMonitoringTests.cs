using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

namespace Pons.Radarr.Tests;

public sealed class BatchMonitoringTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task BatchMonitoring_UsesOneNarrowWriteAfterAllIdentityChecks(bool monitored)
    {
        using var handler = new Handler((request, index) => index switch
        {
            0 => Reply("{\"id\":7,\"monitored\":true}"),
            1 => Reply("{\"id\":8,\"monitored\":true}"),
            _ => Reply("[{\"id\":8,\"monitored\":" + (monitored ? "true" : "false") + "},{\"id\":7,\"monitored\":" + (monitored ? "true" : "false") + "}]"),
        });
        using var http = new HttpClient(handler);

        var movies = await Create(http).SetMoviesMonitoredAsync([7, 8], monitored, Token);

        movies.Select(movie => movie.Id).ShouldBe([8, 7]);
        movies.All(movie => movie.MonitoredState == monitored).ShouldBeTrue();
        handler.Paths.ShouldBe(["/proxy/api/v3/movie/7", "/proxy/api/v3/movie/8", "/proxy/api/v3/movie/editor"]);
        handler.Methods.ShouldBe([HttpMethod.Get, HttpMethod.Get, HttpMethod.Put]);
        using var body = JsonDocument.Parse(handler.Body!);
        body.RootElement.EnumerateObject().Count().ShouldBe(2);
        body.RootElement.GetProperty("movieIds").EnumerateArray().Select(id => id.GetInt32()).ShouldBe([7, 8]);
        body.RootElement.GetProperty("monitored").GetBoolean().ShouldBe(monitored);
    }

    [Fact]
    public async Task SelectedIds_AreCopiedBeforeFirstAwait()
    {
        int[] ids = [7, 8];
        using var handler = new Handler((request, index) =>
        {
            if (index == 0)
            { ids[1] = 99; }
            return Reply(index == 0 ? "{\"id\":7}" : index == 1 ? "{\"id\":8}" : "[{\"id\":7,\"monitored\":false},{\"id\":8,\"monitored\":false}]");
        });
        using var http = new HttpClient(handler);

        await Create(http).SetMoviesMonitoredAsync(ids, false, Token);

        handler.Paths[1].ShouldBe("/proxy/api/v3/movie/8");
        using var body = JsonDocument.Parse(handler.Body!);
        body.RootElement.GetProperty("movieIds").EnumerateArray().Select(id => id.GetInt32()).ShouldBe([7, 8]);
    }

    [Fact]
    public async Task MissingSelectedMovie_PreventsTheWholeWrite()
    {
        using var handler = new Handler((request, index) => index == 0 ? Reply("{\"id\":7}") : Reply("private", HttpStatusCode.NotFound));
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<RadarrException>(() => Create(http).SetMoviesMonitoredAsync([7, 8], false, Token));

        error.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        handler.Methods.ShouldBe([HttpMethod.Get, HttpMethod.Get]);
    }

    [Theory]
    [InlineData("[{\"id\":7,\"monitored\":false}]")]
    [InlineData("[{\"id\":7,\"monitored\":false},{\"id\":7,\"monitored\":false}]")]
    [InlineData("[{\"id\":7,\"monitored\":false},{\"id\":9,\"monitored\":false}]")]
    [InlineData("[{\"id\":7,\"monitored\":false},{\"id\":8}]")]
    [InlineData("[{\"id\":7,\"monitored\":false},{\"id\":8,\"monitored\":true}]")]
    [InlineData("[null,null]")]
    public async Task IncompleteBatchReply_DoesNotAcknowledgeSuccess(string after)
    {
        using var handler = new Handler((request, index) => Reply(index == 0 ? "{\"id\":7}" : index == 1 ? "{\"id\":8}" : after));
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<RadarrException>(() => Create(http).SetMoviesMonitoredAsync([7, 8], false, Token));

        error.Message.ShouldContain("unconfirmed");
        handler.Methods.Count(m => m == HttpMethod.Put).ShouldBe(1);
    }

    [Fact]
    public async Task DefaultPipeline_DoesNotReplayTheBatchWrite()
    {
        using var handler = new Handler((request, index) => request.Method == HttpMethod.Put
            ? Reply("private", HttpStatusCode.ServiceUnavailable) : Reply(index == 0 ? "{\"id\":7}" : "{\"id\":8}"));
        var services = new ServiceCollection();
        services.AddRadarr(o => { o.BaseAddress = new Uri("https://example.test/proxy"); o.ApiKey = "example-key"; });
        services.AddHttpClient(RadarrClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(RadarrClient.HttpClientName + "-standard", o =>
        {
            o.Retry.Delay = TimeSpan.Zero;
            o.Retry.UseJitter = false;
            o.Retry.MaxRetryAttempts = 1;
        });
        using var provider = services.BuildServiceProvider();

        await Should.ThrowAsync<RadarrException>(() => provider.GetRequiredService<IRadarrClient>().SetMoviesMonitoredAsync([7, 8], false, Token));

        handler.Methods.Count(m => m == HttpMethod.Put).ShouldBe(1);
    }

    [Fact]
    public void InvalidBatchSelections_AreRejectedBeforeHttp()
    {
        using var handler = new Handler((request, index) => Reply("{}"));
        using var http = new HttpClient(handler);
        var client = Create(http);

        Should.Throw<ArgumentNullException>(() => client.SetMoviesMonitoredAsync(null!, false, Token));
        Should.Throw<ArgumentException>(() => client.SetMoviesMonitoredAsync([], false, Token));
        Should.Throw<ArgumentException>(() => client.SetMoviesMonitoredAsync([7, 7], false, Token));
        Should.Throw<ArgumentException>(() => client.SetMoviesMonitoredAsync([7, 0], false, Token));

        handler.Paths.ShouldBeEmpty();
    }

    private static RadarrClient Create(HttpClient http) => new(http, Options.Create(new RadarrOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "example-key",
    }));

    private static HttpResponseMessage Reply(string body, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(body) };

    private sealed class Handler(Func<HttpRequestMessage, int, HttpResponseMessage> response) : HttpMessageHandler
    {
        internal List<string> Paths { get; } = [];
        internal List<HttpMethod> Methods { get; } = [];
        internal string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Paths.Add(request.RequestUri!.PathAndQuery);
            Methods.Add(request.Method);
            if (request.Content is not null)
            { Body = await request.Content.ReadAsStringAsync(cancellationToken); }
            return response(request, Paths.Count - 1);
        }
    }
}
