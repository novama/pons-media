using System.Net;

namespace Pons.Seerr.Tests;

public sealed class ReadTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("status", "status?checkUpdateAvailable=false", "status")]
    [InlineData("search", "search?query=A%20%26%20B%2B%2F%E9%9B%AA&page=1&language=en", "catalog")]
    [InlineData("movies", "discover/movies?page=1", "catalog")]
    [InlineData("tv-discover", "discover/tv?page=1", "catalog")]
    [InlineData("trending", "discover/trending?page=2&mediaType=tv&timeWindow=week", "catalog")]
    [InlineData("movie", "movie/550?language=en", "movie")]
    [InlineData("tv", "tv/1396", "tv")]
    [InlineData("season", "tv/1396/season/0", "season")]
    [InlineData("requests", "request?take=10&skip=20&filter=pending&sort=modified&sortDirection=asc&requestedBy=2&mediaType=tv", "requests")]
    [InlineData("counts", "request/count", "counts")]
    [InlineData("request", "request/12", "request")]
    [InlineData("media", "media?take=20&skip=0&filter=partial&sort=mediaAdded", "media")]
    [InlineData("users", "user?take=20&skip=0&sort=displayname&sortDirection=asc&q=A%26B", "users")]
    [InlineData("user", "user/2", "user")]
    [InlineData("quota", "user/2/quota", "quota")]
    [InlineData("radarrs", "service/radarr", "servers")]
    [InlineData("sonarrs", "service/sonarr", "servers")]
    [InlineData("radarr", "service/radarr/0", "service")]
    [InlineData("sonarr", "service/sonarr/0", "service")]
    public async Task Reads_UseExpectedRoutesAndProviderModels(string operation, string path, string fixture)
    {
        using var handler = new SeerrTestHandler(await SeerrTestHandler.Fixture(fixture));
        using var http = new HttpClient(handler);
        ISeerrClient client = SeerrTestHandler.Client(http);

        switch (operation)
        {
            case "status":
                (await client.GetSystemStatusAsync(false, Token)).Version.ShouldBe("3.5.2");
                break;
            case "search":
                var catalog = await client.SearchAsync("A & B+/雪", new SeerrCatalogQuery { Language = "en" }, Token);
                catalog.Results.Select(r => r.MediaType).ShouldBe(["movie", "tv", "person"]);
                catalog.Results[0].VoteAverage.ShouldBe(8.5);
                catalog.Results[2].KnownFor.ShouldBeEmpty();
                catalog.AdditionalData["futurePage"].GetBoolean().ShouldBeTrue();
                break;
            case "movies":
                (await client.DiscoverMoviesAsync(cancellationToken: Token)).Results.Count.ShouldBe(3);
                break;
            case "tv-discover":
                (await client.DiscoverTvAsync(cancellationToken: Token)).Results.Count.ShouldBe(3);
                break;
            case "trending":
                await client.GetTrendingAsync(new SeerrTrendingQuery { Page = 2, MediaType = "tv", TimeWindow = "week" }, Token);
                break;
            case "movie":
                var movie = (await client.GetMovieAsync(550, "en", Token))!;
                movie.Id.ShouldBe(550);
                movie.MediaInfo!.Id.ShouldBe(10);
                movie.MediaInfo.Status.ShouldBe(5);
                movie.MediaInfo.Status4k.ShouldBe(1);
                movie.AdditionalData["futureMovie"].GetInt32().ShouldBe(1);
                break;
            case "tv":
                var tv = (await client.GetTvAsync(1396, cancellationToken: Token))!;
                tv.NumberOfSeasons.ShouldBe(2);
                tv.MediaInfo!.Seasons.Single().Status4k.ShouldBe(1);
                break;
            case "season":
                (await client.GetSeasonAsync(1396, 0, cancellationToken: Token))!.Episodes.Single().SeasonNumber.ShouldBe(0);
                break;
            case "requests":
                var requests = await client.GetRequestsAsync(new SeerrRequestQuery { Take = 10, Skip = 20, Filter = "pending", Sort = "modified", SortDirection = "asc", RequestedBy = 2, MediaType = "tv" }, Token);
                requests.PageInfo!.Results.ShouldBe(1);
                requests.Results.Single().ModifiedBy!.Value.GetString().ShouldBe("unmodeled modifier");
                requests.Results.Single().Seasons.Single().Status.ShouldBe(1);
                break;
            case "counts":
                (await client.GetRequestCountsAsync(Token)).Pending.ShouldBe(1);
                break;
            case "request":
                (await client.GetRequestAsync(12, Token))!.Status.ShouldBe(1);
                break;
            case "media":
                (await client.GetMediaAsync(new SeerrMediaQuery { Filter = "partial", Sort = "mediaAdded" }, Token)).Results.Single().TmdbId.ShouldBe(550);
                break;
            case "users":
                (await client.GetUsersAsync(new SeerrUserQuery { Sort = "displayname", SortDirection = "asc", Search = "A&B" }, Token)).Results.Single().Permissions.ShouldBe(8589934592);
                break;
            case "user":
                (await client.GetUserAsync(2, Token))!.DisplayName.ShouldBe("Example");
                break;
            case "quota":
                (await client.GetUserQuotaAsync(2, Token)).Tv!.Restricted.ShouldBe(true);
                break;
            case "radarrs":
                (await client.GetRadarrServersAsync(Token)).Single().Id.ShouldBe(0);
                break;
            case "sonarrs":
                (await client.GetSonarrServersAsync(Token)).Single().ActiveTags.ShouldBe([4]);
                break;
            case "radarr":
                (await client.GetRadarrServerAsync(0, Token))!.RootFolders.Single().FreeSpace.ShouldBe(9000000000);
                break;
            case "sonarr":
                var service = (await client.GetSonarrServerAsync(0, Token))!;
                service.Profiles.Single().Id.ShouldBe(3);
                service.LanguageProfiles.Single().Name.ShouldBe("English");
                service.Tags.Single().Label.ShouldBe("Example");
                break;
        }

        handler.Path.ShouldBe("/proxy/api/v1/" + path);
        handler.Method.ShouldBe(HttpMethod.Get);
        handler.Body.ShouldBeNull();
        handler.Calls.ShouldBe(1);
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("movie")]
    [InlineData("tv")]
    [InlineData("season")]
    [InlineData("request")]
    [InlineData("user")]
    [InlineData("radarr")]
    [InlineData("sonarr")]
    public async Task SingleReads_NotFoundReturnNull(string operation)
    {
        using var handler = new SeerrTestHandler("private", HttpStatusCode.NotFound);
        using var http = new HttpClient(handler);
        var client = SeerrTestHandler.Client(http);

        object? result = operation switch
        {
            "movie" => await client.GetMovieAsync(1, cancellationToken: Token),
            "tv" => await client.GetTvAsync(1, cancellationToken: Token),
            "season" => await client.GetSeasonAsync(1, 0, cancellationToken: Token),
            "request" => await client.GetRequestAsync(1, Token),
            "user" => await client.GetUserAsync(1, Token),
            "radarr" => await client.GetRadarrServerAsync(0, Token),
            _ => await client.GetSonarrServerAsync(0, Token),
        };

        result.ShouldBeNull();
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("invalid")]
    public async Task InvalidJsonOrNull_ThrowsProviderException(string body)
    {
        using var handler = new SeerrTestHandler(body);
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<SeerrException>(() => SeerrTestHandler.Client(http).GetRequestCountsAsync(Token));

        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public async Task ListFailures_PreserveStatusAndExcludePrivateData(HttpStatusCode status)
    {
        using var handler = new SeerrTestHandler("private-response", status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<SeerrException>(() => SeerrTestHandler.Client(http).SearchAsync("private-query", cancellationToken: Token));

        error.StatusCode.ShouldBe(status);
        error.Message.ShouldNotContain("private-response");
        error.Message.ShouldNotContain("private-query");
        error.Message.ShouldNotContain("test-key");
        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task NullListsAndFutureStatusCodes_ArePreserved()
    {
        using var handler = new SeerrTestHandler("""{"id":1,"status":99,"requests":null,"seasons":null}""");
        using var http = new HttpClient(handler);

        var request = (await SeerrTestHandler.Client(http).GetRequestAsync(1, Token))!;

        request.Status.ShouldBe(99);
        request.Seasons.ShouldBeEmpty();
    }
}
