using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Pons.Bazarr.Tests;

public sealed class CatalogReadTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("statistics", "history/stats")]
    [InlineData("languages", "system/languages")]
    [InlineData("movieTags", "movies/tags")]
    [InlineData("seriesTags", "series/tags")]
    public async Task CatalogReads_UseGetAndTheDocumentedResponseShape(string operation, string route)
    {
        using var fixture = JsonDocument.Parse(await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Responses", "CatalogReads.json"), Token));
        using var handler = new Handler(fixture.RootElement.GetProperty(operation).GetRawText());
        using var http = new HttpClient(handler);
        IBazarrClient client = Create(http);

        switch (operation)
        {
            case "statistics":
                {
                    var stats = await client.GetHistoryStatisticsAsync(cancellationToken: Token);
                    stats.Series.Single().Date.ShouldBe(new DateOnly(2026, 12, 1));
                    stats.Series.Single().Count.ShouldBe(2);
                    stats.Movies.Single().Count.ShouldBe(3);
                    stats.AdditionalData["future"].GetString().ShouldBe("kept");
                    break;
                }
            case "languages":
                {
                    var languages = await client.GetLanguagesAsync(cancellationToken: Token);
                    languages[0].Code2.ShouldBe("en");
                    languages[0].Enabled.ShouldBe(true);
                    languages[1].Enabled.ShouldBe(false);
                    break;
                }
            case "movieTags":
                (await client.GetMovieTagsAsync(Token)).Select(x => x.Tag).ShouldBe(["4K & HDR", "日本語"]);
                break;
            default:
                (await client.GetSeriesTagsAsync(Token)).Single().Tag.ShouldBe("4K & HDR");
                break;
        }

        handler.Path.ShouldBe("/proxy/api/" + route);
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task StatisticFilters_EscapeProviderValuesAndPreserveActionCodes()
    {
        using var handler = new Handler("{}");
        using var http = new HttpClient(handler);

        await Create(http).GetHistoryStatisticsAsync(new BazarrHistoryStatisticsQuery
        {
            TimeFrame = "week",
            Action = "2",
            Provider = "A & B+/雪",
            Language = "en:hi",
        }, Token);

        handler.Path.ShouldBe("/proxy/api/history/stats?timeFrame=week&action=2&provider=A%20%26%20B%2B%2F%E9%9B%AA&language=en%3Ahi");
    }

    [Theory]
    [InlineData("week")]
    [InlineData("month")]
    [InlineData("trimester")]
    [InlineData("year")]
    public async Task SupportedStatisticTimeFrames_AreSent(string frame)
    {
        using var handler = new Handler("{}");
        using var http = new HttpClient(handler);

        await Create(http).GetHistoryStatisticsAsync(new BazarrHistoryStatisticsQuery { TimeFrame = frame }, Token);

        handler.Path.ShouldBe("/proxy/api/history/stats?timeFrame=" + frame);
    }

    [Theory]
    [InlineData(true, "true")]
    [InlineData(false, "false")]
    public async Task LanguageHistoryMode_PreservesExplicitBooleanValues(bool history, string expected)
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);

        (await Create(http).GetLanguagesAsync(history, Token)).ShouldBeEmpty();

        handler.Path.ShouldBe("/proxy/api/system/languages?history=" + expected);
    }

    [Fact]
    public async Task LanguageWithoutEnabledField_PreservesUnknownState()
    {
        using var handler = new Handler("""[{"name":"English","code2":"en"}]""");
        using var http = new HttpClient(handler);

        var language = (await Create(http).GetLanguagesAsync(cancellationToken: Token)).Single();

        language.Enabled.ShouldBeNull();
    }

    [Theory]
    [InlineData("Week")]
    [InlineData("day")]
    [InlineData("")]
    [InlineData(" ")]
    public void UnsupportedTimeFrame_IsRejectedBeforeSending(string frame)
    {
        using var handler = new Handler("{}");
        using var http = new HttpClient(handler);

        Should.Throw<ArgumentException>(() => Create(http).GetHistoryStatisticsAsync(
            new BazarrHistoryStatisticsQuery { TimeFrame = frame }, Token));

        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public void EmptyStatisticFilters_AreRejectedBeforeSending()
    {
        using var handler = new Handler("{}");
        using var http = new HttpClient(handler);
        var client = Create(http);

        Should.Throw<ArgumentException>(() => client.GetHistoryStatisticsAsync(new BazarrHistoryStatisticsQuery { Provider = " " }, Token));
        Should.Throw<ArgumentException>(() => client.GetHistoryStatisticsAsync(new BazarrHistoryStatisticsQuery { Action = "" }, Token));
        Should.Throw<ArgumentException>(() => client.GetHistoryStatisticsAsync(new BazarrHistoryStatisticsQuery { Language = " " }, Token));

        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"series\":null,\"movies\":null}")]
    public async Task MissingOrNullStatisticLists_AreEmpty(string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        var stats = await Create(http).GetHistoryStatisticsAsync(cancellationToken: Token);

        stats.Series.ShouldBeEmpty();
        stats.Movies.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"data\":null}")]
    [InlineData("[]")]
    public async Task MissingTagEnvelopeData_Throws(string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<BazarrException>(() => Create(http).GetMovieTagsAsync(Token));

        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task EmptyTagArray_IsAccepted()
    {
        using var handler = new Handler("{\"data\":[]}");
        using var http = new HttpClient(handler);

        (await Create(http).GetMovieTagsAsync(Token)).ShouldBeEmpty();
        (await Create(http).GetSeriesTagsAsync(Token)).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("not JSON")]
    public async Task InvalidStatisticsResponse_Throws(string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<BazarrException>(() => Create(http).GetHistoryStatisticsAsync(cancellationToken: Token));

        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task FailedRead_PreservesStatusWithoutExposingQueryOrBody(HttpStatusCode status)
    {
        using var handler = new Handler("{\"message\":\"private-body\"}", status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<BazarrException>(() => Create(http).GetHistoryStatisticsAsync(
            new BazarrHistoryStatisticsQuery { Provider = "private-provider" }, Token));

        error.StatusCode.ShouldBe(status);
        error.Message.ShouldNotContain("private");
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
