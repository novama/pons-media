using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Pons.Bazarr.Tests;

public sealed class ReadOnlyExtensionTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("movies", "movies?radarrid%5B%5D=7&radarrid%5B%5D=8&start=0&length=2")]
    [InlineData("series", "series?seriesid%5B%5D=7&seriesid%5B%5D=8&start=0&length=2")]
    [InlineData("episodes", "episodes?episodeid%5B%5D=7&episodeid%5B%5D=8")]
    [InlineData("providers", "providers")]
    public async Task TargetedReads_UseGetAndServerIdentifierFilters(string operation, string path)
    {
        using var handler = JsonHandler("""
            {"total":1,"data":[{"radarrId":7,"sonarrSeriesId":7,"sonarrEpisodeId":7,
            "name":"Example Provider","status":"Throttled","retry":"in 2 hours"}]}
            """);
        using var http = new HttpClient(handler);
        IBazarrClient client = Create(http);
        switch (operation)
        {
            case "movies":
                (await client.GetMoviesByIdsAsync([7, 8], Token)).Single().RadarrId.ShouldBe(7);
                break;
            case "series":
                (await client.GetSeriesByIdsAsync([7, 8], Token)).Single().SonarrSeriesId.ShouldBe(7);
                break;
            case "episodes":
                (await client.GetEpisodesByIdsAsync([7, 8], Token)).Single().SonarrEpisodeId.ShouldBe(7);
                break;
            default:
                var provider = (await client.GetProviderStatusAsync(Token)).Single();
                provider.Name.ShouldBe("Example Provider");
                provider.Status.ShouldBe("Throttled");
                provider.Retry.ShouldBe("in 2 hours");
                break;
        }
        handler.Paths.Single().ShouldBe("/proxy/api/" + path);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LibraryFilters_EncodeOptionalFlagsProfilesAndRepeatedTags(bool series)
    {
        using var handler = JsonHandler("""{"data":[],"total":0}""");
        using var http = new HttpClient(handler);
        var client = Create(http);
        var query = new BazarrLibraryQuery
        {
            Start = 4,
            Length = 12,
            SortBy = "year",
            SortDescending = true,
            Monitored = false,
            MissingSubtitles = true,
            LanguageProfileId = 2,
            AudioLanguage = "A & B+/雪",
            Tags = ["family", "kids & adults"],
        };
        if (series)
        {
            await client.GetSeriesPageAsync(query, Token);
        }
        else
        {
            await client.GetMoviesPageAsync(query, Token);
        }
        handler.Paths.Single().ShouldBe("/proxy/api/" + (series ? "series" : "movies") +
            "?start=4&length=12&sort_by=year&sort_order=desc&monitored=false&missing=true&profileid=2" +
            "&audio_language=A%20%26%20B%2B%2F%E9%9B%AA&tags%5B%5D=family&tags%5B%5D=kids%20%26%20adults");
    }

    [Fact]
    public async Task MissingProfileFilter_IsDistinctFromAnUnspecifiedProfile()
    {
        using var handler = JsonHandler("""{"data":[],"total":0}""");
        using var http = new HttpClient(handler);
        await Create(http).GetMoviesPageAsync(new BazarrLibraryQuery { WithoutLanguageProfile = true }, Token);
        handler.Paths[0].ShouldContain("&profileid=none");
        await Create(http).GetMoviesPageAsync(new BazarrLibraryQuery(), Token);
        handler.Paths[1].ShouldNotContain("profileid");
        handler.Paths[1].ShouldNotContain("monitored");
    }

    [Theory]
    [InlineData("movies")]
    [InlineData("series")]
    [InlineData("wantedMovies")]
    [InlineData("wantedEpisodes")]
    [InlineData("movieHistory")]
    [InlineData("episodeHistory")]
    public async Task Pagination_IsLazyAndAdvancesByReturnedItemCount(string operation)
    {
        using var handler = new Handler(call => Page(3, call));
        using var http = new HttpClient(handler);
        var sequence = Source(Create(http), operation);
        handler.Paths.ShouldBeEmpty();

        (await CollectAsync(sequence)).Count.ShouldBe(3);

        handler.Paths.Count.ShouldBe(3);
        handler.Paths[0].ShouldContain("start=0&length=50");
        handler.Paths[1].ShouldContain("start=1&length=50");
        handler.Paths[2].ShouldContain("start=2&length=50");
    }

    [Fact]
    public async Task Pagination_PreservesFiltersAcrossPages()
    {
        using var handler = new Handler(call => Page(2, call));
        using var http = new HttpClient(handler);
        await CollectAsync(Create(http).EnumerateMoviesAsync(new BazarrLibraryQuery
        {
            MissingSubtitles = true,
            LanguageProfileId = 3,
            Tags = ["family"],
        }, cancellationToken: Token));
        handler.Paths.Count.ShouldBe(2);
        foreach (var path in handler.Paths)
        {
            path.ShouldContain("missing=true&profileid=3&tags%5B%5D=family");
        }
    }

    [Fact]
    public async Task Pagination_CancellationAndEarlyDisposalAvoidFurtherRequests()
    {
        using var handler = new Handler(_ => Page(10, 7));
        using var http = new HttpClient(handler);
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Token);
        await using var iterator = Create(http).EnumerateMoviesAsync(cancellationToken: Token).GetAsyncEnumerator(cancellation.Token);
        (await iterator.MoveNextAsync()).ShouldBeTrue();
        await cancellation.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => iterator.MoveNextAsync().AsTask());
        handler.Paths.Count.ShouldBe(1);

        await foreach (var movie in Create(http).EnumerateMoviesAsync(cancellationToken: Token))
        {
            movie.RadarrId.ShouldBe(7);
            break;
        }
        handler.Paths.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Pagination_LimitAndServerErrorsPropagate()
    {
        using var handler = new Handler(_ => Page(10, 7));
        using var http = new HttpClient(handler);
        await Assert.ThrowsAsync<BazarrException>(() => CollectAsync(
            Create(http).EnumerateMoviesAsync(maxPages: 1, cancellationToken: Token)));
        handler.Paths.Count.ShouldBe(1);

        using var failure = new Handler(call => call == 1 ? Page(10, 7) :
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        using var failedHttp = new HttpClient(failure);
        var error = await Assert.ThrowsAsync<BazarrException>(() => CollectAsync(
            Create(failedHttp).EnumerateMoviesAsync(cancellationToken: Token)));
        error.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        failure.Paths.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Pagination_StopsOnEmptyPagesAndDoesNotOverflowOffsets()
    {
        using var handler = new Handler(call => call == 1 ? Page(10, 7) :
            JsonResponse("""{"data":null,"total":10}"""));
        using var http = new HttpClient(handler);
        (await CollectAsync(Create(http).EnumerateMoviesAsync(cancellationToken: Token))).Count.ShouldBe(1);
        handler.Paths.Count.ShouldBe(2);

        using var boundary = new Handler(_ => Page(int.MaxValue, 7));
        using var boundaryHttp = new HttpClient(boundary);
        (await CollectAsync(Create(boundaryHttp).EnumerateMoviesAsync(new BazarrLibraryQuery
        {
            Start = int.MaxValue,
        }, cancellationToken: Token))).Count.ShouldBe(1);
        boundary.Paths.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData("movies")]
    [InlineData("series")]
    [InlineData("episodes")]
    public void InvalidSelections_AreRejectedBeforeSending(string operation)
    {
        using var handler = JsonHandler("{}");
        using var http = new HttpClient(handler);
        var client = Create(http);
        Action<IReadOnlyList<int>> call = operation switch
        {
            "movies" => ids => { _ = client.GetMoviesByIdsAsync(ids, Token); }
            ,
            "series" => ids => { _ = client.GetSeriesByIdsAsync(ids, Token); }
            ,
            _ => ids => { _ = client.GetEpisodesByIdsAsync(ids, Token); }
            ,
        };
        Assert.Throws<ArgumentNullException>(() => call(null!));
        Assert.Throws<ArgumentException>(() => call([]));
        Assert.Throws<ArgumentOutOfRangeException>(() => call([0]));
        handler.Paths.ShouldBeEmpty();
    }

    [Fact]
    public void InvalidLibraryQueries_AreRejectedBeforeSending()
    {
        using var handler = JsonHandler("{}");
        using var http = new HttpClient(handler);
        var client = Create(http);
        foreach (var query in new[]
                 {
                     new BazarrLibraryQuery { Start = -1 }, new BazarrLibraryQuery { Length = 0 },
                     new BazarrLibraryQuery { SortBy = " " }, new BazarrLibraryQuery { LanguageProfileId = 0 },
                     new BazarrLibraryQuery { LanguageProfileId = 2, WithoutLanguageProfile = true },
                     new BazarrLibraryQuery { Tags = [" "] },
                 })
        {
            Assert.ThrowsAny<ArgumentException>(() => { _ = client.GetMoviesPageAsync(query, Token); });
            Assert.ThrowsAny<ArgumentException>(() => { _ = client.GetSeriesPageAsync(query, Token); });
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = client.EnumerateMoviesAsync(maxPages: 0, cancellationToken: Token); });
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _ = client.EnumerateWantedMoviesAsync(
            new BazarrPageQuery { Length = 0 }, cancellationToken: Token);
        });
        handler.Paths.ShouldBeEmpty();
    }

    private static IAsyncEnumerable<object> Source(BazarrClient client, string operation) => operation switch
    {
        "movies" => client.EnumerateMoviesAsync(cancellationToken: Token),
        "series" => client.EnumerateSeriesAsync(cancellationToken: Token),
        "wantedMovies" => client.EnumerateWantedMoviesAsync(cancellationToken: Token),
        "wantedEpisodes" => client.EnumerateWantedEpisodesAsync(cancellationToken: Token),
        "movieHistory" => client.EnumerateMovieHistoryAsync(cancellationToken: Token),
        _ => client.EnumerateEpisodeHistoryAsync(cancellationToken: Token),
    };

    private static async Task<List<T>> CollectAsync<T>(IAsyncEnumerable<T> source)
    {
        var items = new List<T>();
        await foreach (var item in source.WithCancellation(Token))
        {
            items.Add(item);
        }
        return items;
    }

    private static HttpResponseMessage Page(int total, int id) => JsonResponse(JsonSerializer.Serialize(new
    {
        total,
        data = new[] { new { radarrId = id, sonarrSeriesId = id, sonarrEpisodeId = id, action = id } },
    }));

    private static HttpResponseMessage JsonResponse(string json) => new() { Content = new StringContent(json) };
    private static Handler JsonHandler(string json) => new(_ => JsonResponse(json));
    private static BazarrClient Create(HttpClient http) => new(http, Options.Create(new BazarrOptions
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
            Paths.Add(request.RequestUri!.PathAndQuery);
            return Task.FromResult(response(Paths.Count));
        }
    }
}
