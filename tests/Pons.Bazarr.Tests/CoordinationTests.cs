using System.Net;
using Microsoft.Extensions.Options;

namespace Pons.Bazarr.Tests;

public sealed class CoordinationTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Settings_ExposeOnlyWhitelistedNullableFlags()
    {
        using var handler = new Handler("""
            {"general":{"use_radarr":true,"use_sonarr":false,"apikey":"secret-key"},
             "radarr":{"only_monitored":true,"sync_only_monitored_movies":false,"apikey":"secret-radarr","ip":"private-host"},
             "sonarr":{"only_monitored":false,"sync_only_monitored_series":true,"sync_only_monitored_episodes":null,"apikey":"secret-sonarr"},
             "providers":{"password":"secret-password"},"notifications":{"url":"secret-url"}}
            """);
        using var http = new HttpClient(handler);

        var settings = await Create(http).GetCoordinationSettingsAsync(Token);

        settings.UseRadarr.ShouldBe(true);
        settings.UseSonarr.ShouldBe(false);
        settings.DownloadOnlyMonitoredMovies.ShouldBe(true);
        settings.DownloadOnlyMonitoredEpisodes.ShouldBe(false);
        settings.SyncOnlyMonitoredMovies.ShouldBe(false);
        settings.SyncOnlyMonitoredSeries.ShouldBe(true);
        settings.SyncOnlyMonitoredEpisodes.ShouldBeNull();
        settings.ToString().ShouldNotContain("secret");
        settings.ToString().ShouldNotContain("private-host");
        typeof(BazarrCoordinationSettings).GetProperties().Select(p => p.PropertyType).ShouldAllBe(t => t == typeof(bool?));
        handler.Path.ShouldBe("/proxy/api/system/settings");
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"general\":null,\"radarr\":{},\"sonarr\":null}")]
    public async Task MissingSettings_AreUnknownRatherThanFalse(string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        var settings = await Create(http).GetCoordinationSettingsAsync(Token);

        settings.UseRadarr.ShouldBeNull();
        settings.UseSonarr.ShouldBeNull();
        settings.DownloadOnlyMonitoredMovies.ShouldBeNull();
        settings.DownloadOnlyMonitoredEpisodes.ShouldBeNull();
        settings.SyncOnlyMonitoredMovies.ShouldBeNull();
        settings.SyncOnlyMonitoredSeries.ShouldBeNull();
        settings.SyncOnlyMonitoredEpisodes.ShouldBeNull();
    }

    [Theory]
    [InlineData("{\"radarr\":{\"only_monitored\":\"secret-invalid-type\"}}")]
    [InlineData("{\"private-secret-property\":")]
    [InlineData("null")]
    [InlineData("[]")]
    public async Task InvalidSettings_NeverExposeParserDetailsOrRawData(string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<BazarrException>(() => Create(http).GetCoordinationSettingsAsync(Token));

        error.ToString().ShouldNotContain("secret-invalid-type");
        error.ToString().ShouldNotContain("private-secret-property");
        error.InnerException.ShouldBeNull();
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task Tasks_PreserveRunningFalseAndUnknownAndDisplayTimes()
    {
        using var handler = new Handler("""
            {"data":[{"job_id":"sync_movies","job_running":true,"name":"Sync movies","interval":"every hour","next_run_in":"in an hour","next_run_time":"in an hour"},
            {"job_id":"sync_episodes","job_running":false}, {"job_id":"future"}, {"job_id":"nullable","job_running":null}]}
            """);
        using var http = new HttpClient(handler);

        var tasks = await Create(http).GetScheduledTasksAsync(Token);

        tasks[0].IsRunning.ShouldBe(true);
        tasks[1].IsRunning.ShouldBe(false);
        tasks[2].IsRunning.ShouldBeNull();
        tasks[3].IsRunning.ShouldBeNull();
        tasks[0].JobId.ShouldBe("sync_movies");
        tasks[0].NextRunTime.ShouldBe("in an hour");
        handler.Path.ShouldBe("/proxy/api/system/tasks");
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("{}", false)]
    [InlineData("{\"subtitles\":null,\"missing_subtitles\":null,\"audio_language\":null}", false)]
    [InlineData("{\"subtitles\":[],\"missing_subtitles\":[],\"audio_language\":[],\"monitored\":false}", true)]
    public async Task SubtitleSnapshots_DistinguishUnknownFromExplicitEmpty(string entry, bool present)
    {
        using var handler = new Handler("{\"data\":[" + entry + "]}");
        using var http = new HttpClient(handler);
        var client = Create(http);

        var movie = (await client.GetMoviesByIdsAsync([7], Token)).Single();
        var episode = (await client.GetEpisodesByIdsAsync([8], Token)).Single();

        movie.HasMonitoredValue.ShouldBe(present);
        movie.HasSubtitlesValue.ShouldBe(present);
        movie.HasMissingSubtitlesValue.ShouldBe(present);
        movie.HasAudioLanguageValue.ShouldBe(present);
        movie.Subtitles.ShouldBeEmpty();
        movie.MissingSubtitles.ShouldBeEmpty();
        episode.HasMonitoredValue.ShouldBe(present);
        episode.HasSubtitlesValue.ShouldBe(present);
        episode.HasMissingSubtitlesValue.ShouldBe(present);
        episode.HasAudioLanguageValue.ShouldBe(present);
    }

    [Theory]
    [InlineData("{}", false)]
    [InlineData("{\"monitored\":false}", true)]
    public async Task SeriesAndProgressSnapshots_PreserveBooleanPresence(string entry, bool present)
    {
        using var handler = new Handler("{\"data\":[" + entry + "]}");
        using var http = new HttpClient(handler);
        var series = (await Create(http).GetSeriesByIdsAsync([7], Token)).Single();
        series.HasMonitoredValue.ShouldBe(present);

        using var jobs = new Handler("{\"data\":[" + (present ? "{\"is_progress\":false}" : "{}") + "]}");
        using var jobsHttp = new HttpClient(jobs);
        var job = (await Create(jobsHttp).GetJobsAsync(Token)).Single();
        job.HasProgressValue.ShouldBe(present);
        job.IsProgress.ShouldBeFalse();
    }

    [Theory]
    [InlineData("{\"data\":null}")]
    [InlineData("{}")]
    [InlineData("{\"data\":{}}")]
    [InlineData("{\"data\":[null]}")]
    [InlineData("{\"data\":[{\"job_running\":\"unknown\"}]}")]
    public async Task InvalidTaskReplies_AreNotIdleSnapshots(string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<BazarrException>(() => Create(http).GetScheduledTasksAsync(Token));

        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task HttpFailures_PreserveStatusWithoutSettingsBody(HttpStatusCode status)
    {
        using var handler = new Handler("secret-settings-document", status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<BazarrException>(() => Create(http).GetCoordinationSettingsAsync(Token));

        error.StatusCode.ShouldBe(status);
        error.ToString().ShouldNotContain("secret-settings-document");
    }

    private static BazarrClient Create(HttpClient http) => new(http, Options.Create(new BazarrOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "example-key",
    }));

    private sealed class Handler(string body, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        internal string? Path { get; private set; }
        internal bool Disposed { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            request.Method.ShouldBe(HttpMethod.Get);
            request.Content.ShouldBeNull();
            request.Headers.GetValues("X-Api-Key").Single().ShouldBe("example-key");
            Path = request.RequestUri!.PathAndQuery;
            return Task.FromResult(new HttpResponseMessage(status) { Content = new TrackedContent(body, () => Disposed = true) });
        }
    }

    private sealed class TrackedContent(string body, Action dispose) : StringContent(body)
    {
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            { dispose(); }
            base.Dispose(disposing);
        }
    }
}
