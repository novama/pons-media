using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Pons.Bazarr.Tests;

public sealed class DiagnosticReadTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("movies")]
    [InlineData("episodes")]
    public async Task BlacklistReads_PreserveServerFieldsWithoutInventingTotals(string kind)
    {
        using var fixture = JsonDocument.Parse(await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Responses", "DiagnosticReads.json"), Token));
        using var handler = new Handler(fixture.RootElement.GetProperty(kind).GetRawText());
        using var http = new HttpClient(handler);
        IBazarrClient client = Create(http);
        var query = new BazarrPageQuery { Start = 10, Length = 5 };

        if (kind == "movies")
        {
            var entry = (await client.GetMovieBlacklistAsync(query, Token)).Single();
            entry.RadarrId.ShouldBe(7);
            entry.SubtitleId.ShouldBe("example-subtitle");
            entry.Language!.Hi.ShouldBeTrue();
            entry.Timestamp.ShouldBe("2 minutes ago");
            entry.ParsedTimestamp.ShouldBe("12/12/26 10:11:12");
            entry.AdditionalData["future"].GetString().ShouldBe("kept");
        }
        else
        {
            var entry = (await client.GetEpisodeBlacklistAsync(query, Token)).Single();
            entry.SonarrSeriesId.ShouldBe(3);
            entry.EpisodeNumber.ShouldBe("1x2");
            entry.EpisodeTitle.ShouldBe("Example episode");
            entry.SubtitleId.ShouldBe("episode-subtitle");
            entry.Language!.Forced.ShouldBeTrue();
            entry.ParsedTimestamp.ShouldBe("12/12/26 09:11:12");
        }

        handler.Path.ShouldBe("/proxy/api/" + kind + "/blacklist?start=10&length=5");
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task DefaultSelection_IsBoundedAndEmptyDataIsAccepted()
    {
        using var handler = new Handler("{\"data\":[]}");
        using var http = new HttpClient(handler);
        var client = Create(http);

        (await client.GetMovieBlacklistAsync(cancellationToken: Token)).ShouldBeEmpty();
        handler.Path.ShouldBe("/proxy/api/movies/blacklist?start=0&length=50");
        (await client.GetEpisodeBlacklistAsync(cancellationToken: Token)).ShouldBeEmpty();
        handler.Path.ShouldBe("/proxy/api/episodes/blacklist?start=0&length=50");
    }

    [Theory]
    [InlineData(-1, 10)]
    [InlineData(0, 0)]
    [InlineData(0, -1)]
    public void InvalidSelection_IsRejectedBeforeHttp(int start, int length)
    {
        using var handler = new Handler("{\"data\":[]}");
        using var http = new HttpClient(handler);
        var client = Create(http);
        var query = new BazarrPageQuery { Start = start, Length = length };

        Should.Throw<ArgumentOutOfRangeException>(() => client.GetMovieBlacklistAsync(query, Token));
        Should.Throw<ArgumentOutOfRangeException>(() => client.GetEpisodeBlacklistAsync(query, Token));

        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"data\":null}")]
    [InlineData("[]")]
    [InlineData("null")]
    [InlineData("not JSON")]
    public async Task MissingOrMalformedData_ThrowsAndDisposes(string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<BazarrException>(() => Create(http).GetEpisodeBlacklistAsync(cancellationToken: Token));

        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task FailedListRead_PreservesStatusWithoutServerBody(HttpStatusCode status)
    {
        using var handler = new Handler("private-body", status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<BazarrException>(() => Create(http).GetMovieBlacklistAsync(cancellationToken: Token));

        error.StatusCode.ShouldBe(status);
        error.Message.ShouldNotContain("private-body");
        handler.Disposed.ShouldBeTrue();
    }

    private static BazarrClient Create(HttpClient http) => new(http, Options.Create(new BazarrOptions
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
