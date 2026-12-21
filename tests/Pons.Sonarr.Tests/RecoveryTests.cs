using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly.Timeout;

namespace Pons.Sonarr.Tests;

/// <summary>Offline contracts derived from the pinned provider controllers and command types.</summary>
public sealed class RecoveryTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("[]", 0)]
    [InlineData("[{\"id\":7}]", 1)]
    public async Task CatalogIdRead_UsesInstalledLibraryFilter(string body, int count)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        var result = await Create(http).GetSeriesByTvdbIdAsync(123, Token);

        result.Count.ShouldBe(count);
        handler.Path.ShouldBe("/proxy/api/v3/series?tvdbId=123");
        handler.Method.ShouldBe(HttpMethod.Get);
        handler.Body.ShouldBeNull();
        if (count > 0)
        {
            result[0].Id.ShouldBe(7);
        }
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("{}", HttpStatusCode.OK)]
    [InlineData("", HttpStatusCode.OK)]
    [InlineData("", HttpStatusCode.NoContent)]
    public async Task FailureMarker_AcknowledgesStatusWithoutRequiringJson(string body, HttpStatusCode status)
    {
        using var handler = new Handler(body, status);
        using var http = new HttpClient(handler);

        await Create(http).MarkHistoryItemFailedAsync(12, Token);

        handler.Calls.ShouldBe(1);
        handler.Path.ShouldBe("/proxy/api/v3/history/failed/12");
        handler.Method.ShouldBe(HttpMethod.Post);
        handler.Body.ShouldBeNull();
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task Search_CopiesSelectionAndReturnsAcceptanceWithoutPolling()
    {
        var selection = new[] { 7, 8 };
        using var handler = new Handler("""{"id":12,"name":"episodesearch","status":"futureState"}""")
        {
            AfterDispatch = () => selection[0] = 99,
        };
        using var http = new HttpClient(handler);

        var result = await Create(http).SearchEpisodesAsync(selection, Token);

        result.Id.ShouldBe(12);
        result.Name.ShouldBe("episodesearch");
        result.Status.ShouldBe("futureState");
        handler.Calls.ShouldBe(1);
        handler.Path.ShouldBe("/proxy/api/v3/command");
        handler.Method.ShouldBe(HttpMethod.Post);
        using var payload = JsonDocument.Parse(handler.Body!);
        payload.RootElement.EnumerateObject().Count().ShouldBe(2);
        payload.RootElement.GetProperty("name").GetString().ShouldBe("EpisodeSearch");
        payload.RootElement.GetProperty("episodeIds").EnumerateArray().Select(x => x.GetInt32()).ShouldBe([7, 8]);
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task SeasonSearch_PreservesSeasonIncludingSpecials(int season)
    {
        using var handler = new Handler("""{"id":12,"name":"SeasonSearch","status":"queued"}""");
        using var http = new HttpClient(handler);

        var result = await Create(http).SearchSeasonAsync(7, season, Token);

        result.Id.ShouldBe(12);
        handler.Calls.ShouldBe(1);
        handler.Method.ShouldBe(HttpMethod.Post);
        handler.Path.ShouldBe("/proxy/api/v3/command");
        using var payload = JsonDocument.Parse(handler.Body!);
        payload.RootElement.EnumerateObject().Count().ShouldBe(3);
        payload.RootElement.GetProperty("name").GetString().ShouldBe("SeasonSearch");
        payload.RootElement.GetProperty("seriesId").GetInt32().ShouldBe(7);
        payload.RootElement.GetProperty("seasonNumber").GetInt32().ShouldBe(season);
    }

    [Theory]
    [InlineData("search", "{}")]
    [InlineData("search", "null")]
    [InlineData("search", "")]
    [InlineData("search", "not-json")]
    [InlineData("search", "{\"id\":0,\"name\":\"EpisodeSearch\"}")]
    [InlineData("search", "{\"id\":12,\"name\":\"WrongCommand\"}")]
    [InlineData("season", "{\"id\":12,\"name\":\"EpisodeSearch\"}")]
    [InlineData("season", "{\"name\":\"SeasonSearch\"}")]
    public async Task InvalidCommandReply_LeavesSubmissionUnconfirmed(string operation, string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<SonarrException>(() => Invoke(Create(http), operation, Token));

        error.Message.ShouldContain("unconfirmed");
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("read", HttpStatusCode.NotFound)]
    [InlineData("failed", HttpStatusCode.NotFound)]
    [InlineData("failed", HttpStatusCode.Conflict)]
    [InlineData("failed", HttpStatusCode.InternalServerError)]
    [InlineData("search", HttpStatusCode.NotFound)]
    [InlineData("search", HttpStatusCode.Conflict)]
    [InlineData("search", HttpStatusCode.InternalServerError)]
    [InlineData("season", HttpStatusCode.NotFound)]
    [InlineData("season", HttpStatusCode.Conflict)]
    [InlineData("season", HttpStatusCode.InternalServerError)]
    public async Task HttpFailures_PreserveStatusWithoutProviderBody(string operation, HttpStatusCode status)
    {
        using var handler = new Handler("private-provider-body", status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<SonarrException>(() => Invoke(Create(http), operation, Token));

        error.StatusCode.ShouldBe(status);
        error.ToString().ShouldNotContain("private-provider-body");
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("failed", "503")]
    [InlineData("failed", "429")]
    [InlineData("failed", "network")]
    [InlineData("failed", "timeout")]
    [InlineData("search", "503")]
    [InlineData("search", "429")]
    [InlineData("search", "network")]
    [InlineData("search", "timeout")]
    [InlineData("season", "503")]
    [InlineData("season", "429")]
    [InlineData("season", "network")]
    [InlineData("season", "timeout")]
    public async Task StandardPipeline_NeverReplaysWrites(string operation, string failure)
    {
        var status = failure == "429" ? HttpStatusCode.TooManyRequests : HttpStatusCode.ServiceUnavailable;
        using var handler = new Handler("private-body", status) { Failure = failure };
        using var services = Build(handler);

        Func<Task> action = () => Invoke(services.GetRequiredService<ISonarrClient>(), operation, Token);
        if (failure == "network")
        {
            await Should.ThrowAsync<HttpRequestException>(action);
        }
        else if (failure == "timeout")
        {
            await Should.ThrowAsync<TimeoutRejectedException>(action);
        }
        else
        {
            await Should.ThrowAsync<SonarrException>(action);
        }
        handler.Calls.ShouldBe(1);
    }

    [Fact]
    public async Task StandardPipeline_RetriesCatalogReads()
    {
        using var handler = new Handler("[]", HttpStatusCode.ServiceUnavailable) { SucceedAfterFirst = true };
        using var services = Build(handler);

        (await services.GetRequiredService<ISonarrClient>().GetSeriesByTvdbIdAsync(123, Token)).ShouldBeEmpty();

        handler.Calls.ShouldBe(2);
    }

    [Theory]
    [InlineData("failed", false)]
    [InlineData("failed", true)]
    [InlineData("search", false)]
    [InlineData("search", true)]
    [InlineData("season", false)]
    [InlineData("season", true)]
    public async Task CallerCancellation_PreservesCancellationWithoutReplay(string operation, bool afterDispatch)
    {
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Token);
        using var handler = new Handler("{}") { AfterDispatch = afterDispatch ? cancellation.Cancel : null };
        using var http = new HttpClient(handler);
        if (!afterDispatch)
        {
            await cancellation.CancelAsync();
        }

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Invoke(Create(http), operation, cancellation.Token));

        handler.Calls.ShouldBe(afterDispatch ? 1 : 0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidIdentifiers_AreRejectedBeforeHttp(int id)
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        var client = Create(http);

        Should.Throw<ArgumentOutOfRangeException>(() => client.GetSeriesByTvdbIdAsync(id, Token)).ParamName.ShouldBe("tvdbId");
        Should.Throw<ArgumentOutOfRangeException>(() => client.MarkHistoryItemFailedAsync(id, Token)).ParamName.ShouldBe("historyId");
        Should.Throw<ArgumentOutOfRangeException>(() => client.SearchSeasonAsync(id, 0, Token)).ParamName.ShouldBe("seriesId");
        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public void InvalidSelections_AreRejectedBeforeHttp()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        var client = Create(http);

        Should.Throw<ArgumentNullException>(() => client.SearchEpisodesAsync(null!, Token)).ParamName.ShouldBe("episodeIds");
        foreach (var selection in new int[][] { [], [0], [-1], [7, 7], [7, -1] })
        {
            Should.Throw<ArgumentException>(() => client.SearchEpisodesAsync(selection, Token)).ParamName.ShouldBe("episodeIds");
        }
        Should.Throw<ArgumentOutOfRangeException>(() => client.SearchSeasonAsync(7, -1, Token)).ParamName.ShouldBe("seasonNumber");
        handler.Calls.ShouldBe(0);
    }

    private static Task Invoke(ISonarrClient client, string operation, CancellationToken token) => operation switch
    {
        "read" => client.GetSeriesByTvdbIdAsync(123, token),
        "failed" => client.MarkHistoryItemFailedAsync(12, token),
        "search" => client.SearchEpisodesAsync([7, 8], token),
        "season" => client.SearchSeasonAsync(7, 0, token),
        _ => throw new ArgumentException("Unknown test operation.", nameof(operation)),
    };

    private static SonarrClient Create(HttpClient http) => new(http, Options.Create(new SonarrOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "example-key",
    }));

    private static ServiceProvider Build(Handler handler)
    {
        var services = new ServiceCollection();
        services.AddSonarr(o => { o.BaseAddress = new Uri("https://example.test/proxy"); o.ApiKey = "example-key"; });
        services.AddHttpClient(SonarrClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(SonarrClient.HttpClientName + "-standard", o =>
        {
            o.Retry.Delay = TimeSpan.Zero;
            o.Retry.UseJitter = false;
            o.Retry.MaxRetryAttempts = 1;
        });
        return services.BuildServiceProvider();
    }

    private sealed class Handler(string body, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        internal int Calls { get; private set; }
        internal string? Path { get; private set; }
        internal HttpMethod? Method { get; private set; }
        internal string? Body { get; private set; }
        internal bool Disposed { get; private set; }
        internal bool SucceedAfterFirst { get; init; }
        internal string? Failure { get; init; }
        internal Action? AfterDispatch { get; init; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Calls++;
            Path = request.RequestUri!.PathAndQuery;
            Method = request.Method;
            request.Headers.GetValues("X-Api-Key").Single().ShouldBe("example-key");
            request.Headers.Accept.Single().MediaType.ShouldBe("application/json");
            AfterDispatch?.Invoke();
            cancellationToken.ThrowIfCancellationRequested();
            Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            if (Failure == "network")
            {
                throw new HttpRequestException("Synthetic uncertain outcome.");
            }
            if (Failure == "timeout")
            {
                throw new TimeoutRejectedException("Synthetic attempt timeout.");
            }
            return new HttpResponseMessage(SucceedAfterFirst && Calls > 1 ? HttpStatusCode.OK : status)
            {
                Content = new TrackedContent(body, () => Disposed = true),
            };
        }
    }

    private sealed class TrackedContent(string body, Action onDispose) : StringContent(body)
    {
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                onDispose();
            }
            base.Dispose(disposing);
        }
    }
}
