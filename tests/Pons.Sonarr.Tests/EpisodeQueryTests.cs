using System.Net;
using Microsoft.Extensions.Options;

namespace Pons.Sonarr.Tests;

public sealed class EpisodeQueryTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("series", "seriesId=7")]
    [InlineData("specials", "seriesId=7&seasonNumber=0")]
    [InlineData("ids", "episodeIds=11&episodeIds=13")]
    [InlineData("file", "episodeFileId=12")]
    [InlineData("includes", "seriesId=7&includeSeries=true&includeEpisodeFile=true&includeImages=true")]
    [InlineData("false", "seriesId=7&includeSeries=false&includeEpisodeFile=false&includeImages=false")]
    public async Task QueryEpisodes_UsesSelectionAndPreservesRelatedData(string selection, string expected)
    {
        var fixture = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Responses", "FilteredEpisodes.json"), Token);
        using var handler = new Handler(fixture);
        using var http = new HttpClient(handler);
        var query = selection switch
        {
            "specials" => new SonarrEpisodeQuery { SeriesId = 7, SeasonNumber = 0 },
            "ids" => new SonarrEpisodeQuery { EpisodeIds = [11, 13] },
            "file" => new SonarrEpisodeQuery { EpisodeFileId = 12 },
            "includes" => new SonarrEpisodeQuery { SeriesId = 7, IncludeSeries = true, IncludeEpisodeFile = true, IncludeImages = true },
            "false" => new SonarrEpisodeQuery { SeriesId = 7, IncludeSeries = false, IncludeEpisodeFile = false, IncludeImages = false },
            _ => new SonarrEpisodeQuery { SeriesId = 7 },
        };
        ISonarrClient client = Create(http);

        var episodes = await client.QueryEpisodesAsync(query, Token);

        episodes.Select(e => e.Id).ShouldBe([11, 13]);
        episodes[0].SeasonNumber.ShouldBe(0);
        episodes[0].Series!.Id.ShouldBe(7);
        episodes[0].EpisodeFile!.Size.ShouldBe(9000000000);
        episodes[0].Images.Single().CoverType.ShouldBe("screenshot");
        episodes[1].Images.ShouldBeEmpty();
        handler.Path.ShouldBe("/proxy/api/v3/episode?" + expected);
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("empty")]
    [InlineData("series+ids")]
    [InlineData("series+file")]
    [InlineData("ids+file")]
    [InlineData("all")]
    [InlineData("season+ids")]
    [InlineData("season+file")]
    [InlineData("bad-series")]
    [InlineData("bad-file")]
    [InlineData("bad-episode")]
    [InlineData("bad-season")]
    public void InvalidEpisodeSelectors_AreRejectedBeforeHttp(string selection)
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        var query = selection switch
        {
            "series+ids" => new SonarrEpisodeQuery { SeriesId = 7, EpisodeIds = [11] },
            "series+file" => new SonarrEpisodeQuery { SeriesId = 7, EpisodeFileId = 12 },
            "ids+file" => new SonarrEpisodeQuery { EpisodeIds = [11], EpisodeFileId = 12 },
            "all" => new SonarrEpisodeQuery { SeriesId = 7, EpisodeIds = [11], EpisodeFileId = 12 },
            "season+ids" => new SonarrEpisodeQuery { SeasonNumber = 1, EpisodeIds = [11] },
            "season+file" => new SonarrEpisodeQuery { SeasonNumber = 1, EpisodeFileId = 12 },
            "bad-series" => new SonarrEpisodeQuery { SeriesId = 0 },
            "bad-file" => new SonarrEpisodeQuery { EpisodeFileId = -1 },
            "bad-episode" => new SonarrEpisodeQuery { EpisodeIds = [11, 0] },
            "bad-season" => new SonarrEpisodeQuery { SeriesId = 7, SeasonNumber = -1 },
            _ => new SonarrEpisodeQuery(),
        };

        var error = Should.Throw<ArgumentException>(() => Create(http).QueryEpisodesAsync(query, Token));

        error.ParamName.ShouldBe("query");
        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public void NullEpisodeQuery_IsRejectedBeforeHttp()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);

        Should.Throw<ArgumentNullException>(() => Create(http).QueryEpisodesAsync(null!, Token));

        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("not JSON")]
    public async Task InvalidEpisodeArray_ThrowsAndDisposes(string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<SonarrException>(() => Create(http).QueryEpisodesAsync(new SonarrEpisodeQuery { SeriesId = 7 }, Token));

        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task UnmatchedSelector_ReturnsEmptyArray()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);

        (await Create(http).QueryEpisodesAsync(new SonarrEpisodeQuery { EpisodeFileId = 12 }, Token)).ShouldBeEmpty();
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task FailedEpisodeQuery_PreservesStatusWithoutBodyDetails(HttpStatusCode status)
    {
        using var handler = new Handler("private-body", status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<SonarrException>(() => Create(http).QueryEpisodesAsync(new SonarrEpisodeQuery { SeriesId = 7 }, Token));

        error.StatusCode.ShouldBe(status);
        error.Message.ShouldNotContain("private-body");
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task EpisodeQuery_PropagatesCancellation()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();

        await Should.ThrowAsync<OperationCanceledException>(() => Create(http).QueryEpisodesAsync(new SonarrEpisodeQuery { SeriesId = 7 }, cancelled.Token));

        handler.Calls.ShouldBe(0);
    }

    private static SonarrClient Create(HttpClient http) => new(http, Options.Create(new SonarrOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "example-key",
    }));

    private sealed class Handler(string body, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        internal string? Path { get; private set; }
        internal int Calls { get; private set; }
        internal bool Disposed { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            request.Method.ShouldBe(HttpMethod.Get);
            request.Content.ShouldBeNull();
            request.Headers.GetValues("X-Api-Key").Single().ShouldBe("example-key");
            request.Headers.Accept.Single().MediaType.ShouldBe("application/json");
            Calls++;
            Path = request.RequestUri!.PathAndQuery;
            return Task.FromResult(new HttpResponseMessage(status) { Content = new TrackedContent(body, () => Disposed = true) });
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
