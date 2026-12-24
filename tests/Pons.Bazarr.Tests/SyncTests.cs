using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Timeout;

namespace Pons.Bazarr.Tests;

public sealed class SyncTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(false, "/proxy/api/movies?radarrid=7&action=sync")]
    [InlineData(true, "/proxy/api/series?seriesid=7&action=sync")]
    public async Task Sync_UsesPatchAndFixedAction(bool series, string path)
    {
        using var handler = new Handler(HttpStatusCode.NoContent);
        using var services = Build(handler);
        var client = services.GetRequiredService<IBazarrClient>();

        await Sync(client, series, 7);

        handler.Calls.ShouldBe(1);
        handler.Request!.Method.ShouldBe(HttpMethod.Patch);
        handler.Request.RequestUri!.PathAndQuery.ShouldBe(path);
        handler.Request.Content.ShouldBeNull();
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public async Task Sync_HttpFailuresAreSafeAndNotRetried(HttpStatusCode status)
    {
        using var handler = new Handler(status);
        using var services = Build(handler);
        var client = services.GetRequiredService<IBazarrClient>();

        var error = await Should.ThrowAsync<BazarrException>(() => client.SyncMovieAsync(7, Token));

        error.StatusCode.ShouldBe(status);
        error.ToString().ShouldNotContain("private server response");
        handler.Calls.ShouldBe(1);
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, -1)]
    public async Task Sync_InvalidIdsSendNothing(bool series, int id)
    {
        using var handler = new Handler(HttpStatusCode.NoContent);
        using var services = Build(handler);
        await Should.ThrowAsync<ArgumentOutOfRangeException>(() => Sync(services.GetRequiredService<IBazarrClient>(), series, id));
        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public async Task Sync_OnlyMarkedRequestsGetLongerAttemptAndTotalTimeouts()
    {
        using var handler = new Handler(HttpStatusCode.NoContent);
        using var services = Build(handler);
        var options = services.GetRequiredService<IOptionsMonitor<HttpStandardResilienceOptions>>()
            .Get(BazarrClient.HttpClientName + "-standard");
        await services.GetRequiredService<IBazarrClient>().SyncSeriesAsync(7, Token);
        using var read = new HttpRequestMessage(HttpMethod.Get, "https://example.test/proxy/api/series");
        var context = ResilienceContextPool.Shared.Get(Token);
        try
        {
            context.SetRequestMessage(handler.Request);
            var args = new TimeoutGeneratorArguments(context);
            (await options.AttemptTimeout.TimeoutGenerator!(args)).ShouldBe(TimeSpan.FromSeconds(90));
            (await options.TotalRequestTimeout.TimeoutGenerator!(args)).ShouldBe(TimeSpan.FromSeconds(90));

            context.SetRequestMessage(read);
            (await options.AttemptTimeout.TimeoutGenerator!(args)).ShouldBe(options.AttemptTimeout.Timeout);
            (await options.TotalRequestTimeout.TimeoutGenerator!(args)).ShouldBe(options.TotalRequestTimeout.Timeout);
        }
        finally
        {
            ResilienceContextPool.Shared.Return(context);
        }
    }

    private static Task Sync(IBazarrClient client, bool series, int id) =>
        series ? client.SyncSeriesAsync(id, Token) : client.SyncMovieAsync(id, Token);

    private static ServiceProvider Build(Handler handler)
    {
        var services = new ServiceCollection();
        services.AddBazarr(options =>
        {
            options.BaseAddress = new Uri("https://example.test/proxy");
            options.ApiKey = "example-key";
        });
        services.AddHttpClient(BazarrClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(BazarrClient.HttpClientName + "-standard", options =>
        {
            options.Retry.Delay = TimeSpan.Zero;
            options.Retry.UseJitter = false;
        });
        return services.BuildServiceProvider();
    }

    private sealed class Handler(HttpStatusCode status) : HttpMessageHandler
    {
        internal int Calls { get; private set; }
        internal HttpRequestMessage? Request { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            Request = request;
            request.Headers.GetValues("X-Api-Key").Single().ShouldBe("example-key");
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = status == HttpStatusCode.NoContent ? null : new StringContent("private server response"),
            });
        }
    }
}
