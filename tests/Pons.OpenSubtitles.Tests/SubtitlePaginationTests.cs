using System.Net;

namespace Pons.OpenSubtitles.Tests;

public sealed class SubtitlePaginationTests : IDisposable
{
    private const string Api = "https://api.opensubtitles.com/api/v1/";
    private readonly RecordedOpenSubtitlesHandler _handler = new();
    private readonly OpenSubtitlesClient _client;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    public SubtitlePaginationTests()
    {
        _client = new OpenSubtitlesClient(() => new HttpClient(_handler, disposeHandler: false),
            new OpenSubtitlesOptions { ApiKey = "key", UserAgent = "Tests v1", MinRequestInterval = TimeSpan.Zero },
            TimeProvider.System);
    }

    public void Dispose()
    {
        _client.Dispose();
        _handler.Dispose();
    }

    private void Page(int page, int totalPages, string data) => _handler.Answer(HttpMethod.Get,
        Api + "subtitles?languages=en" + (page == 1 ? "" : "&page=" +
            page.ToString(System.Globalization.CultureInfo.InvariantCulture)), HttpStatusCode.OK,
        $$"""{"page":{{page}},"total_pages":{{totalPages}},"total_count":5,"data":{{data}}} """);

    [Fact]
    public async Task Enumeration_IsLazyAndDoesNotPrefetch()
    {
        Page(1, 2, """[{"id":"1"},{"id":"2"}]""");
        Page(2, 2, """[{"id":"3"}]""");
        var languages = new List<string> { "en" };
        var items = _client.EnumerateSubtitlesAsync(new SubtitleSearch { Languages = languages },
            cancellationToken: Token);
        languages[0] = "es"; // the request snapshot keeps the original selection
        _handler.Requests.ShouldBeEmpty();
        await using var iterator = items.GetAsyncEnumerator(Token);

        (await iterator.MoveNextAsync()).ShouldBeTrue();
        iterator.Current.Id.ShouldBe("1");
        _handler.Requests.Count.ShouldBe(1);
        (await iterator.MoveNextAsync()).ShouldBeTrue();
        iterator.Current.Id.ShouldBe("2");
        _handler.Requests.Count.ShouldBe(1);
        (await iterator.MoveNextAsync()).ShouldBeTrue();
        iterator.Current.Id.ShouldBe("3");
        _handler.Requests.Count.ShouldBe(2);
        (await iterator.MoveNextAsync()).ShouldBeFalse();
    }

    [Fact]
    public async Task Enumeration_DisposeEarly_DoesNotFetchNextPage()
    {
        Page(1, 2, """[{"id":"1"}]""");
        await using (var iterator = _client.EnumerateSubtitlesAsync(new SubtitleSearch { Languages = ["en"] }, cancellationToken: Token)
                         .GetAsyncEnumerator(Token))
        {
            (await iterator.MoveNextAsync()).ShouldBeTrue();
        }

        _handler.Requests.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Enumeration_CancelsBetweenItemsForEitherToken(bool tokenOnEnumerator)
    {
        Page(1, 2, """[{"id":"1"},{"id":"2"}]""");
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Token);
        var items = _client.EnumerateSubtitlesAsync(new SubtitleSearch { Languages = ["en"] },
            cancellationToken: tokenOnEnumerator ? Token : cancellation.Token);
        await using var iterator = items.GetAsyncEnumerator(tokenOnEnumerator ? cancellation.Token : Token);
        (await iterator.MoveNextAsync()).ShouldBeTrue();

        await cancellation.CancelAsync();

        await Should.ThrowAsync<OperationCanceledException>(() => iterator.MoveNextAsync().AsTask());
        _handler.Requests.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Enumeration_RespectsStartingPageAndStopsOnAnEmptyPage()
    {
        Page(4, 10, "[]");
        await using var iterator = _client.EnumerateSubtitlesAsync(new SubtitleSearch
        {
            Languages = ["en"],
            Page = 4,
        }, cancellationToken: Token).GetAsyncEnumerator(Token);

        (await iterator.MoveNextAsync()).ShouldBeFalse();

        _handler.Requests.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Enumeration_PageLimit_ThrowsWithoutFetchingAnotherPage()
    {
        Page(1, 2, """[{"id":"1"}]""");
        await using var iterator = _client.EnumerateSubtitlesAsync(new SubtitleSearch { Languages = ["en"] },
            maxPages: 1, cancellationToken: Token).GetAsyncEnumerator(Token);
        (await iterator.MoveNextAsync()).ShouldBeTrue();

        await Should.ThrowAsync<OpenSubtitlesException>(() => iterator.MoveNextAsync().AsTask());

        _handler.Requests.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Enumeration_MismatchedPage_IsRejectedBeforeYielding()
    {
        _handler.Answer(HttpMethod.Get, Api + "subtitles?languages=en", HttpStatusCode.OK,
            """{"page":2,"total_pages":3,"data":[{"id":"wrong"}]}""");
        await using var iterator = _client.EnumerateSubtitlesAsync(new SubtitleSearch { Languages = ["en"] }, cancellationToken: Token)
            .GetAsyncEnumerator(Token);

        await Should.ThrowAsync<OpenSubtitlesException>(() => iterator.MoveNextAsync().AsTask());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Enumeration_InvalidLimit_ThrowsBeforeEnumeration(int limit)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => _client.EnumerateSubtitlesAsync(
            new SubtitleSearch { Languages = ["en"] }, limit, Token));

        _handler.Requests.ShouldBeEmpty();
    }
}
