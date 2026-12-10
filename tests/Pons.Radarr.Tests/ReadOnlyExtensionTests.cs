using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Pons.Radarr.Tests;

public sealed class ReadOnlyExtensionTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("files", "moviefile?movieId=7")]
    [InlineData("file", "moviefile/12")]
    [InlineData("selection", "moviefile?movieFileIds=12&movieFileIds=13")]
    [InlineData("missing", "wanted/missing?page=2&pageSize=10&sortKey=movieMetadata.sortTitle&sortDirection=descending&monitored=false")]
    [InlineData("cutoff", "wanted/cutoff?page=2&pageSize=10&sortKey=movieMetadata.sortTitle&sortDirection=descending&monitored=false")]
    public async Task ReadOperations_UseGetAndDeserializeFileDetails(string operation, string route)
    {
        var file = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Responses", "FileDetails.json"), Token);
        var body = operation switch
        {
            "files" or "selection" => "[" + file + "]",
            "file" => file,
            _ => "{\"page\":2,\"pageSize\":10,\"totalRecords\":30,\"records\":[{\"id\":7,\"movieFile\":" + file + "}]}",
        };
        using var handler = new Handler(_ => new HttpResponseMessage { Content = new StringContent(body) });
        using var http = new HttpClient(handler);
        IRadarrClient client = Create(http);
        RadarrMovieFile details;
        switch (operation)
        {
            case "files":
                details = (await client.GetMovieFilesAsync(7, Token)).Single();
                break;
            case "file":
                details = (await client.GetMovieFileAsync(12, Token))!;
                break;
            case "selection":
                details = (await client.GetMovieFilesByIdsAsync([12, 13], Token)).Single();
                break;
            default:
                var query = new RadarrWantedQuery { Page = 2, PageSize = 10, Monitored = false, SortDescending = true };
                var page = operation == "missing"
                    ? await client.GetMissingMoviesAsync(query, Token)
                    : await client.GetUpgradeNeededMoviesAsync(query, Token);
                details = page.Records.Single().MovieFile!;
                break;
        }

        details.Size.ShouldBe(9000000000);
        details.QualityCutoffNotMet.ShouldBeTrue();
        details.MediaInfo!.VideoDynamicRange.ShouldBe("HDR");
        details.MediaInfo.AudioChannels.ShouldBe(5.1);
        details.Languages.Single().Name.ShouldBe("English");
        details.CustomFormats.Single().Name.ShouldBe("Preferred");
        details.CustomFormatScore.ShouldBe(100);
        handler.Paths.Single().ShouldBe("/proxy/api/v3/" + route);
    }

    [Fact]
    public async Task QueueAndHistoryFilters_PreserveRepeatedKeysAndEscapeValues()
    {
        using var handler = JsonHandler("""{"records":[{"id":1,"statusMessages":[{"title":"Import","messages":["No matching folder"]}]}]}""");
        using var http = new HttpClient(handler);
        var client = Create(http);
        var queue = await client.GetQueuePageAsync(new RadarrQueueQuery
        {
            MovieIds = [7, 8],
            Statuses = ["queued", "futureStatus"],
            Protocol = "torrent",
            IncludeMovie = false,
        }, Token);
        queue.Records.Single().StatusMessages.Single().Messages.Single().ShouldBe("No matching folder");
        handler.Paths[0].ShouldBe("/proxy/api/v3/queue?page=1&pageSize=50&sortKey=timeleft&sortDirection=ascending" +
            "&movieIds=7&movieIds=8&status=queued&status=futureStatus&protocol=torrent&includeMovie=false");

        await client.GetHistoryPageAsync(new RadarrHistoryQuery
        {
            MovieIds = [7, 8],
            EventTypes = [0, 3],
            DownloadId = "A & B+/雪",
            IncludeMovie = true,
        }, Token);
        handler.Paths[1].ShouldBe("/proxy/api/v3/history?page=1&pageSize=50&sortKey=date&sortDirection=descending" +
            "&movieIds=7&movieIds=8&eventType=0&eventType=3&downloadId=A%20%26%20B%2B%2F%E9%9B%AA&includeMovie=true");
    }

    [Fact]
    public async Task IncludedResources_AreAvailableInQueueAndHistory()
    {
        using var handler = JsonHandler("""{"records":[{"movie":{"id":7,"title":"Example"}}]}""");
        using var http = new HttpClient(handler);
        var client = Create(http);
        var queue = await client.GetQueuePageAsync(new RadarrQueueQuery
        {
            IncludeMovie = true,
        }, Token);
        var history = await client.GetHistoryPageAsync(new RadarrHistoryQuery
        {
            IncludeMovie = true,
        }, Token);
        queue.Records.Single().Movie!.Title.ShouldBe("Example");
        history.Records.Single().Movie!.Id.ShouldBe(7);
    }

    [Fact]
    public async Task File404_IsNullAndNullCollectionsAreEmpty()
    {
        using var missing = new Handler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));
        using var http = new HttpClient(missing);
        (await Create(http).GetMovieFileAsync(12, Token)).ShouldBeNull();

        using var handler = JsonHandler("""{"id":12,"languages":null,"customFormats":null}""");
        using var valid = new HttpClient(handler);
        var file = (await Create(valid).GetMovieFileAsync(12, Token))!;
        file.Languages.ShouldBeEmpty();
        file.CustomFormats.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("queue")]
    [InlineData("history")]
    [InlineData("missing")]
    [InlineData("cutoff")]
    public async Task Pagination_IsLazyAndAdoptsServerPageSize(string operation)
    {
        using var handler = new Handler(call => Page(call, 1, 2, call));
        using var http = new HttpClient(handler);
        var source = Source(Create(http), operation);
        handler.Paths.ShouldBeEmpty();

        var ids = await CollectIdsAsync(source);

        ids.ShouldBe([1, 2]);
        handler.Paths.Count.ShouldBe(2);
        handler.Paths[0].ShouldContain("page=1&pageSize=50");
        handler.Paths[1].ShouldContain("page=2&pageSize=1");
    }

    [Fact]
    public async Task Pagination_CancellationAndEarlyDisposalDoNotFetchAnotherPage()
    {
        using var handler = new Handler(call => Page(call, 1, 10, call));
        using var http = new HttpClient(handler);
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Token);
        await using var iterator = Create(http).EnumerateMissingMoviesAsync(cancellationToken: Token)
            .GetAsyncEnumerator(cancellation.Token);
        (await iterator.MoveNextAsync()).ShouldBeTrue();
        await cancellation.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => iterator.MoveNextAsync().AsTask());
        handler.Paths.Count.ShouldBe(1);

        using var early = new Handler(_ => Page(1, 1, 10, 7));
        using var earlyHttp = new HttpClient(early);
        await foreach (var item in Create(earlyHttp).EnumerateMissingMoviesAsync(cancellationToken: Token))
        {
            item.Id.ShouldBe(7);
            break;
        }
        early.Paths.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Pagination_LimitThrowsWithoutSilentlyTruncating()
    {
        using var handler = new Handler(call => Page(call, 1, 10, call));
        using var http = new HttpClient(handler);
        await Assert.ThrowsAsync<RadarrException>(() => CollectIdsAsync(
            Create(http).EnumerateMissingMoviesAsync(maxPages: 1, cancellationToken: Token)));
        handler.Paths.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Pagination_EmptyIntermediatePageStopsAndFailuresPropagate()
    {
        using var handler = new Handler(call => call == 1 ? Page(1, 1, 10, 7) : JsonResponse("""{"records":[]}"""));
        using var http = new HttpClient(handler);
        (await CollectIdsAsync(Create(http).EnumerateMissingMoviesAsync(cancellationToken: Token))).ShouldBe([7]);
        handler.Paths.Count.ShouldBe(2);

        using var failure = new Handler(call => call == 1 ? Page(1, 1, 10, 7) :
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        using var failureHttp = new HttpClient(failure);
        var error = await Assert.ThrowsAsync<RadarrException>(() => CollectIdsAsync(
            Create(failureHttp).EnumerateMissingMoviesAsync(cancellationToken: Token)));
        error.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        failure.Paths.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Pagination_RejectsNonAdvancingMetadataAndHandlesLargeOffsets()
    {
        using var invalid = new Handler(_ => Page(1, 1, 10, 7));
        using var http = new HttpClient(invalid);
        await Assert.ThrowsAsync<RadarrException>(() => CollectIdsAsync(Create(http).EnumerateMissingMoviesAsync(
            new RadarrWantedQuery { Page = 2 }, cancellationToken: Token)));

        using var boundary = new Handler(_ => Page(int.MaxValue, int.MaxValue, int.MaxValue, 7));
        using var boundaryHttp = new HttpClient(boundary);
        (await CollectIdsAsync(Create(boundaryHttp).EnumerateMissingMoviesAsync(
            new RadarrWantedQuery { Page = int.MaxValue, PageSize = int.MaxValue }, cancellationToken: Token)))
            .ShouldBe([7]);
        boundary.Paths.Count.ShouldBe(1);
    }

    [Fact]
    public void InvalidQueriesAndIdentifiers_AreRejectedBeforeSending()
    {
        using var handler = JsonHandler("{}");
        using var http = new HttpClient(handler);
        var client = Create(http);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = client.GetMissingMoviesAsync(
            new RadarrWantedQuery { Page = 0 }, Token);
        });
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = client.GetUpgradeNeededMoviesAsync(
            new RadarrWantedQuery { PageSize = 0 }, Token);
        });
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = client.GetQueuePageAsync(
            new RadarrQueueQuery { MovieIds = [0] }, Token);
        });
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = client.GetHistoryPageAsync(
            new RadarrHistoryQuery { EventTypes = [-1] }, Token);
        });
        Assert.Throws<ArgumentException>(() =>
        {
            _ = client.GetHistoryPageAsync(
            new RadarrHistoryQuery { SortKey = " " }, Token);
        });
        Assert.Throws<ArgumentException>(() => { _ = client.GetMovieFilesByIdsAsync([], Token); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = client.GetMovieFilesByIdsAsync([0], Token); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = client.GetMovieFilesAsync(0, Token); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = client.EnumerateMissingMoviesAsync(maxPages: 0, cancellationToken: Token); });
        handler.Paths.ShouldBeEmpty();
    }

    private static async Task<List<int>> CollectIdsAsync<T>(IAsyncEnumerable<T> source)
    {
        var result = new List<int>();
        await foreach (var item in source.WithCancellation(Token))
        {
            result.Add(item switch
            {
                RadarrMovie media => media.Id,
                RadarrQueueItem queue => queue.Id,
                RadarrHistoryItem history => history.Id,
                _ => throw new InvalidOperationException(),
            });
        }
        return result;
    }

    private static IAsyncEnumerable<object> Source(RadarrClient client, string operation) => operation switch
    {
        "queue" => client.EnumerateQueueAsync(cancellationToken: Token),
        "history" => client.EnumerateHistoryAsync(cancellationToken: Token),
        "missing" => client.EnumerateMissingMoviesAsync(cancellationToken: Token),
        _ => client.EnumerateUpgradeNeededMoviesAsync(cancellationToken: Token),
    };

    private static HttpResponseMessage Page(int page, int size, int total, int id) =>
        JsonResponse(JsonSerializer.Serialize(new { page, pageSize = size, totalRecords = total, records = new[] { new { id } } }));

    private static HttpResponseMessage JsonResponse(string json) => new() { Content = new StringContent(json) };
    private static Handler JsonHandler(string json) => new(_ => JsonResponse(json));
    private static RadarrClient Create(HttpClient http) => new(http, Options.Create(new RadarrOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "key",
    }));

    private sealed class Handler(Func<int, HttpResponseMessage> response) : HttpMessageHandler
    {
        public List<string> Paths { get; } = [];
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            request.Method.ShouldBe(HttpMethod.Get);
            request.Headers.GetValues("X-Api-Key").Single().ShouldBe("key");
            request.RequestUri!.Query.ShouldNotContain("Api-Key");
            Paths.Add(request.RequestUri.PathAndQuery);
            return Task.FromResult(response(Paths.Count));
        }
    }
}
