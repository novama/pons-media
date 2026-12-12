using System.Globalization;
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Pons.Sonarr.Tests;

public sealed class DiagnosticReadTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task SeriesDetailFilter_IsSupportedSeparatelyFromEpisodeSelection()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);

        await Create(http).GetQueueDetailsAsync(new SonarrQueueDetailsQuery { SeriesId = 3, IncludeSeries = true }, Token);

        handler.Path.ShouldBe("/proxy/api/v3/queue/details?seriesId=3&includeSeries=true");
    }

    [Fact]
    public void ConflictingOrInvalidEpisodeFilters_AreRejectedBeforeHttp()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        var client = Create(http);

        Should.Throw<ArgumentException>(() => client.GetQueueDetailsAsync(
            new SonarrQueueDetailsQuery { SeriesId = 3, EpisodeIds = [7] }, Token));
        Should.Throw<ArgumentException>(() => client.GetQueueDetailsAsync(
            new SonarrQueueDetailsQuery { EpisodeIds = [0] }, Token));

        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData("status", "queue/status")]
    [InlineData("details", "queue/details")]
    [InlineData("history", "history/since?date=2026-12-01T00%3A00%3A00.0000000%2B00%3A00")]
    public async Task DiagnosticReads_UseGetAndTypedResponses(string operation, string route)
    {
        using var fixture = JsonDocument.Parse(await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Responses", "DiagnosticReads.json"), Token));
        using var handler = new Handler(fixture.RootElement.GetProperty(operation).GetRawText());
        using var http = new HttpClient(handler);
        ISonarrClient client = Create(http);

        switch (operation)
        {
            case "status":
                var status = await client.GetQueueStatusAsync(Token);
                status.TotalCount.ShouldBe(7);
                status.Count.ShouldBe(5);
                status.UnknownCount.ShouldBe(2);
                status.Errors.ShouldBeTrue();
                status.Warnings.ShouldBeFalse();
                status.UnknownWarnings.ShouldBeTrue();
                status.AdditionalData["future"].GetInt32().ShouldBe(9);
                break;
            case "details":
                var record = (await client.GetQueueDetailsAsync(cancellationToken: Token)).Single();
                record.StatusMessages.Single().Messages.Single().ShouldBe("Path mapping needs attention");
                record.Protocol.ShouldBe("futureProtocol");
                record.CustomFormatScore.ShouldBe(-100);
                record.CustomFormats.Single().Id.ShouldBe(8);
                record.Languages.Single().Name.ShouldBe("English");
                record.Series!.Id.ShouldBe(3);
                record.Episode!.Id.ShouldBe(7);
                record.SeasonNumber.ShouldBe(1);
                record.EpisodeHasFile.ShouldBeTrue();
                break;
            default:
                var events = await client.GetHistorySinceAsync(new SonarrHistorySinceQuery
                {
                    Date = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero),
                }, Token);
                events.Select(x => x.Id).ShouldBe([11, 12]);
                events[0].Date.ShouldBe(events[1].Date);
                events[0].CustomFormatScore.ShouldBe(-100);
                events[0].Languages.Single().Name.ShouldBe("English");
                events[0].QualityCutoffNotMet.ShouldBeTrue();
                events[0].Data["reason"].ShouldBe("Example diagnostic");
                break;
        }

        handler.Path.ShouldBe("/proxy/api/v3/" + route);
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task DetailFilters_PreserveIdentifiersAndExplicitFalseValues()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);

        await Create(http).GetQueueDetailsAsync(new SonarrQueueDetailsQuery { EpisodeIds = [7, 8], IncludeSeries = false, IncludeEpisode = true }, Token);

        handler.Path.ShouldBe("/proxy/api/v3/queue/details?episodeIds=7&episodeIds=8&includeSeries=false&includeEpisode=true");
    }

    [Fact]
    public async Task HistorySince_NormalizesOffsetsToUtcAndPreservesEventCodeZero()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            await Create(http).GetHistorySinceAsync(new SonarrHistorySinceQuery
            {
                Date = new DateTimeOffset(2026, 12, 1, 3, 0, 0, TimeSpan.FromHours(3)),
                EventType = 0,
                IncludeSeries = false,
                IncludeEpisode = true,
            }, Token);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }

        handler.Path.ShouldBe("/proxy/api/v3/history/since?date=2026-12-01T00%3A00%3A00.0000000%2B00%3A00&eventType=0&includeSeries=false&includeEpisode=true");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidDetailIdentifier_IsRejectedBeforeHttp(int id)
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);

        Should.Throw<ArgumentOutOfRangeException>(() => Create(http).GetQueueDetailsAsync(
            new SonarrQueueDetailsQuery { SeriesId = id }, Token));

        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public void HistorySince_RequiresQueryAndNonnegativeEventCode()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        var client = Create(http);

        Should.Throw<ArgumentNullException>(() => client.GetHistorySinceAsync(null!, Token));
        Should.Throw<ArgumentOutOfRangeException>(() => client.GetHistorySinceAsync(new SonarrHistorySinceQuery
        {
            Date = DateTimeOffset.UnixEpoch,
            EventType = -1,
        }, Token));

        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("not JSON")]
    public async Task InvalidDetailArray_ThrowsAndDisposes(string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<SonarrException>(() => Create(http).GetQueueDetailsAsync(cancellationToken: Token));

        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task FailedHistoryRead_PreservesStatusWithoutBodyDetails(HttpStatusCode status)
    {
        using var handler = new Handler("private-body", status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<SonarrException>(() => Create(http).GetHistorySinceAsync(
            new SonarrHistorySinceQuery { Date = DateTimeOffset.UnixEpoch }, Token));

        error.StatusCode.ShouldBe(status);
        error.Message.ShouldNotContain("private-body");
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task EmptyDetailAndHistoryArrays_AreAccepted()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        var client = Create(http);

        (await client.GetQueueDetailsAsync(cancellationToken: Token)).ShouldBeEmpty();
        (await client.GetHistorySinceAsync(new SonarrHistorySinceQuery { Date = DateTimeOffset.UnixEpoch }, Token)).ShouldBeEmpty();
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
