namespace Pons.Seerr.Tests;

public sealed class ValidationTests
{
    [Theory]
    [InlineData("media-id")]
    [InlineData("type")]
    [InlineData("tv-no-seasons")]
    [InlineData("movie-seasons")]
    [InlineData("server")]
    [InlineData("profile")]
    [InlineData("language-profile")]
    [InlineData("user")]
    [InlineData("root")]
    [InlineData("tvdb")]
    public void InvalidCreation_IsRejectedBeforeHttp(string invalid)
    {
        using var handler = new SeerrTestHandler("{}");
        using var http = new HttpClient(handler);
        var request = new SeerrCreateRequest { MediaType = "movie", MediaId = 550 };
        request = invalid switch
        {
            "media-id" => request with { MediaId = 0 },
            "type" => request with { MediaType = "person" },
            "tv-no-seasons" => request with { MediaType = "tv" },
            "movie-seasons" => request with { Seasons = SeerrSeasonSelection.All },
            "server" => request with { ServerId = -1 },
            "profile" => request with { ProfileId = 0 },
            "language-profile" => request with { LanguageProfileId = 0 },
            "user" => request with { UserId = 0 },
            "root" => request with { RootFolder = " " },
            _ => request with { TvdbId = 0 },
        };

        Should.Throw<ArgumentException>(() => SeerrTestHandler.Client(http).CreateRequestAsync(request));

        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("empty")]
    [InlineData("negative")]
    [InlineData("duplicate")]
    [InlineData("movie")]
    public void InvalidUpdateSeasons_AreRejectedBeforeHttp(string invalid)
    {
        using var handler = new SeerrTestHandler("{}");
        using var http = new HttpClient(handler);
        var request = new SeerrUpdateRequest
        {
            MediaType = invalid == "movie" ? "movie" : "tv",
            Seasons = invalid switch
            {
                "missing" => null,
                "empty" => [],
                "negative" => [-1],
                "duplicate" => [1, 1],
                _ => [1],
            }
        };

        Should.Throw<ArgumentException>(() => SeerrTestHandler.Client(http).UpdateRequestAsync(12, request));

        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public void InvalidOrNullInputs_AreRejectedSynchronously()
    {
        using var handler = new SeerrTestHandler("{}");
        using var http = new HttpClient(handler);
        var client = SeerrTestHandler.Client(http);

        Should.Throw<ArgumentNullException>(() => client.CreateRequestAsync(null!));
        Should.Throw<ArgumentNullException>(() => client.UpdateRequestAsync(12, null!));
        Should.Throw<ArgumentException>(() => client.SearchAsync(" "));
        Should.Throw<ArgumentException>(() => client.GetMovieAsync(0));
        Should.Throw<ArgumentException>(() => client.GetTvAsync(-1));
        Should.Throw<ArgumentException>(() => client.GetSeasonAsync(1, -1));
        Should.Throw<ArgumentException>(() => client.GetRequestAsync(0));
        Should.Throw<ArgumentException>(() => client.GetUserAsync(0));
        Should.Throw<ArgumentException>(() => client.GetUserQuotaAsync(0));
        Should.Throw<ArgumentException>(() => client.GetRadarrServerAsync(-1));
        Should.Throw<ArgumentException>(() => client.GetSonarrServerAsync(-1));
        Should.Throw<ArgumentException>(() => client.DeleteRequestAsync(0));
        Should.Throw<ArgumentException>(() => client.ApproveRequestAsync(0));
        Should.Throw<ArgumentException>(() => client.DeclineRequestAsync(0));
        Should.Throw<ArgumentException>(() => client.RetryRequestAsync(0));
        Should.Throw<ArgumentNullException>(() => SeerrSeasonSelection.FromSeasons(null!));
        Should.Throw<ArgumentException>(() => SeerrSeasonSelection.FromSeasons([]));
        Should.Throw<ArgumentException>(() => SeerrSeasonSelection.FromSeasons([-1]));
        Should.Throw<ArgumentException>(() => SeerrSeasonSelection.FromSeasons([1, 1]));

        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public void InvalidQueries_AreRejectedBeforeHttp()
    {
        using var handler = new SeerrTestHandler("{}");
        using var http = new HttpClient(handler);
        var client = SeerrTestHandler.Client(http);

        Should.Throw<ArgumentException>(() => client.SearchAsync("example", new SeerrCatalogQuery { Page = 0 }));
        Should.Throw<ArgumentException>(() => client.DiscoverMoviesAsync(new SeerrCatalogQuery { Language = "\r\n" }));
        Should.Throw<ArgumentException>(() => client.DiscoverTvAsync(new SeerrCatalogQuery { Page = -1 }));
        Should.Throw<ArgumentException>(() => client.GetTrendingAsync(new SeerrTrendingQuery { MediaType = "person" }));
        Should.Throw<ArgumentException>(() => client.GetTrendingAsync(new SeerrTrendingQuery { TimeWindow = "year" }));
        Should.Throw<ArgumentException>(() => client.GetRequestsAsync(new SeerrRequestQuery { Take = 0 }));
        Should.Throw<ArgumentException>(() => client.GetRequestsAsync(new SeerrRequestQuery { RequestedBy = 0 }));
        Should.Throw<ArgumentException>(() => client.GetRequestsAsync(new SeerrRequestQuery { SortDirection = "sideways" }));
        Should.Throw<ArgumentException>(() => client.GetMediaAsync(new SeerrMediaQuery { Skip = -1 }));
        Should.Throw<ArgumentException>(() => client.GetMediaAsync(new SeerrMediaQuery { Filter = "unsupported" }));
        Should.Throw<ArgumentException>(() => client.GetUsersAsync(new SeerrUserQuery { Sort = "unsupported" }));
        Should.Throw<ArgumentException>(() => client.GetUsersAsync(new SeerrUserQuery { Search = " " }));

        handler.Calls.ShouldBe(0);
    }
}
