using System.Net;
using Microsoft.Extensions.Options;

namespace Pons.Plex.Tests;

public sealed class PlexClientTests
{
    private readonly RecordedPlexHandler _handler = new RecordedPlexHandler()
        .Route(HttpMethod.Get, "/identity", "identity.json")
        .Route(HttpMethod.Get, "/", "server-info.json")
        .Route(HttpMethod.Get, "/library/sections/all", "sections.json")
        .Route(HttpMethod.Get, "/library/sections/1/all?X-Plex-Container-Start=0&X-Plex-Container-Size=3",
            "section-1-page.json")
        .Route(HttpMethod.Get, "/library/sections/4/all?X-Plex-Container-Start=0&X-Plex-Container-Size=2",
            "section-4-page.json")
        .Route(HttpMethod.Get, "/library/metadata/1864", "metadata-1864.json")
        .Route(HttpMethod.Get, "/library/metadata/5555", "metadata-5555.json")
        .Route(HttpMethod.Get, "/hubs/search?query=star&limit=3", "hubs-search-star.json")
        .Route(HttpMethod.Get, "/hubs/search?query=angry&sectionId=1&limit=2", "hubs-search-angry-section-1.json");

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private PlexClient Client(string? version = "1.0.0") =>
        new(new HttpClient(_handler), Options.Create(new PlexOptions
        {
            BaseAddress = new Uri("http://plex.test:32400"),
            Token = "test-token",
            ClientIdentifier = "client-1",
            Product = "PonsTests",
            Version = version,
        }));

    [Fact]
    public async Task GetIdentity_SendsTokenAndClientHeadersAndAsksForJson()
    {
        var identity = await Client().GetIdentityAsync(Token);

        (identity.MachineIdentifier, identity.Version, identity.Claimed)
            .ShouldBe(("0123456789abcdef0123456789abcdef01234567", "1.43.6.11212-fa660d0cd", true));
        var request = _handler.Requests.ShouldHaveSingleItem();
        request.RequestUri!.AbsoluteUri.ShouldBe("http://plex.test:32400/identity");
        request.Headers.GetValues("X-Plex-Token").ShouldBe(["test-token"]);
        request.Headers.GetValues("X-Plex-Client-Identifier").ShouldBe(["client-1"]);
        request.Headers.GetValues("X-Plex-Product").ShouldBe(["PonsTests"]);
        request.Headers.GetValues("X-Plex-Version").ShouldBe(["1.0.0"]);
        request.Headers.Accept.ShouldHaveSingleItem().MediaType.ShouldBe("application/json");
        request.RequestUri.Query.ShouldNotContain("test-token");
    }

    [Fact]
    public async Task WithoutVersion_TheHeaderIsLeftOut()
    {
        await Client(version: null).GetIdentityAsync(Token);

        _handler.Requests[0].Headers.Contains("X-Plex-Version").ShouldBeFalse();
    }

    [Fact]
    public async Task GetServerInfo_ReadsNameVersionAndPlatform()
    {
        var info = await Client().GetServerInfoAsync(Token);

        (info.FriendlyName, info.Platform, info.Version, info.MyPlexSigninState, info.Multiuser, info.MyPlexSubscription)
            .ShouldBe(("Pons Test Server", "Linux", "1.43.6.11212-fa660d0cd", "ok", true, true));
        info.UpdatedAt.ShouldBeNull(); // the server writes -1
    }

    [Fact]
    public async Task GetLibrarySections_ReadsFoldersAndFindsThePathsSection()
    {
        var sections = await Client().GetLibrarySectionsAsync(Token);

        sections.Select(s => s.Id).ShouldBe([6, 8, 7, 1, 4, 9]);
        var movies = sections.Single(s => s.Id == 1);
        (movies.Title, movies.Type, movies.Agent, movies.Hidden, movies.Refreshing)
            .ShouldBe(("Movies", "movie", "tv.plex.agents.movie", false, false)); // hidden comes as 0
        movies.Locations.Select(l => l.Path).ShouldBe(["/data/library/movies"]);
        movies.ScannedAt.ShouldBe(DateTimeOffset.FromUnixTimeSeconds(1796623103));
        sections.Single(s => s.Contains("/data/library/movies/8MM (1999) {tmdb-8224}/8MM (1999) - 1080p.mp4")).Id.ShouldBe(1);
        sections.Single(s => s.Contains(@"\DATA\library\anime\shows\Ulises 31 (1981)")).Id.ShouldBe(4);
        sections.Single(s => s.Contains("/data/library/movies")).Id.ShouldBe(1);
        sections.ShouldNotContain(s => s.Contains("/data/library/moviesOld/x.mkv"));
    }

    [Fact]
    public async Task RefreshSection_OneFolder_PostsThePath()
    {
        _handler.Answer(HttpMethod.Post, "/library/sections/1/refresh?path=%2Fdata%2Fmovies%2FDracula%20%281931%29",
            HttpStatusCode.OK);

        await Client().RefreshSectionAsync(1, "/data/movies/Dracula (1931)", cancellationToken: Token);

        _handler.Requests.ShouldHaveSingleItem().Method.ShouldBe(HttpMethod.Post);
    }

    [Fact]
    public async Task RefreshSection_WholeAndForced()
    {
        _handler.Answer(HttpMethod.Post, "/library/sections/2/refresh?force=1", HttpStatusCode.OK);

        await Client().RefreshSectionAsync(2, force: true, cancellationToken: Token);

        _handler.Requests.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task RefreshSection_OlderServerThatOnlyTakesGet_IsAskedAgainWithGet()
    {
        _handler.Answer(HttpMethod.Post, "/library/sections/1/refresh", HttpStatusCode.MethodNotAllowed)
            .Answer(HttpMethod.Get, "/library/sections/1/refresh", HttpStatusCode.OK);

        await Client().RefreshSectionAsync(1, cancellationToken: Token);

        _handler.Requests.Select(r => r.Method.Method).ShouldBe(["POST", "GET"]);
    }

    [Fact]
    public async Task RefreshSection_UnknownSection_Throws()
    {
        var error = await Should.ThrowAsync<PlexException>(() => Client().RefreshSectionAsync(99, cancellationToken: Token));

        error.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CancelSectionRefresh_Deletes()
    {
        _handler.Answer(HttpMethod.Delete, "/library/sections/1/refresh", HttpStatusCode.OK);

        await Client().CancelSectionRefreshAsync(1, Token);

        _handler.Requests.ShouldHaveSingleItem().Method.ShouldBe(HttpMethod.Delete);
    }

    [Fact]
    public async Task GetSectionItems_ReadsThePage()
    {
        var page = await Client().GetSectionItemsAsync(1, 0, 3, Token);

        (page.Offset, page.TotalSize).ShouldBe((0, 1143));
        page.Items.Select(i => i.RatingKey).ShouldBe(["1864", "2", "3"]);
        var movie = page.Items[2];
        (movie.Title, movie.Year, movie.Duration).ShouldBe(("12 Angry Men", (int?)1957, TimeSpan.FromMilliseconds(5781856)));
        movie.AddedAt.ShouldBe(DateTimeOffset.FromUnixTimeSeconds(1691686838));
        movie.Media.ShouldHaveSingleItem().Parts.ShouldHaveSingleItem().File
            .ShouldBe("/data/library/movies/12 Angry Men (1957) {tmdb-389}/12 Angry Men (1957) - 1080p.mp4");
    }

    [Fact]
    public async Task GetSectionItems_Shows_ReadsEpisodeCounts()
    {
        var page = await Client().GetSectionItemsAsync(4, 0, 2, Token);

        var show = page.Items.ShouldHaveSingleItem();
        (show.RatingKey, show.Type, show.Title, show.LeafCount, show.ChildCount)
            .ShouldBe(("5555", "show", "Ulysses 31", (int?)26, (int?)1));
    }

    [Fact]
    public async Task GetSectionItems_WithoutPagingInTheAnswer_UsesTheCount()
    {
        _handler.Answer(HttpMethod.Get, "/library/sections/2/all?X-Plex-Container-Start=0&X-Plex-Container-Size=50",
            HttpStatusCode.OK, """{"MediaContainer":{"size":1,"Metadata":[{"ratingKey":"7","type":"movie","title":"Nosferatu"}]}}""");

        var page = await Client().GetSectionItemsAsync(2, cancellationToken: Token);

        (page.Offset, page.TotalSize).ShouldBe((0, 1));
        page.Items.ShouldHaveSingleItem().Title.ShouldBe("Nosferatu");
    }

    [Fact]
    public async Task GetMetadata_ReadsDetailsPeopleIdsAndFiles()
    {
        var item = (await Client().GetMetadataAsync("1864", Token))!;

        (item.Title, item.Type, item.Year, item.ContentRating, item.Studio, item.LibrarySectionId)
            .ShouldBe(("8MM", "movie", (int?)1999, "R", "Global Medien KG", (int?)1));
        item.PlexId.ShouldBe("plex://movie/5d7768314de0ee001fccaa5f");
        item.OriginallyAvailableAt.ShouldBe(new DateOnly(1999, 2, 25));
        item.Duration.ShouldBe(TimeSpan.FromMilliseconds(7399475));
        item.Genres.Select(g => g.Tag).ShouldBe(["Mystery", "Thriller", "Crime", "Drama"]);
        (item.ExternalId("imdb"), item.ExternalId("tmdb"), item.ExternalId("tvdb://")).ShouldBe(("tt0134273", "8224", "2249"));
        item.ExternalId("anidb").ShouldBeNull();
        var part = item.Media.ShouldHaveSingleItem().Parts.ShouldHaveSingleItem();
        (part.Id, part.Size).ShouldBe((4006, 2140772604L));
        part.File.ShouldBe("/data/library/movies/8MM (1999) {tmdb-8224}/8MM (1999) - 1080p.mp4");
        item.Roles.Count.ShouldBe(53);
    }

    [Fact]
    public async Task GetMetadata_Show()
    {
        var item = (await Client().GetMetadataAsync("5555", Token))!;

        (item.Title, item.OriginalTitle, item.Type, item.LeafCount).ShouldBe(("Ulysses 31", "Ulysse 31", "show", (int?)26));
        item.ExternalId("tvdb").ShouldBe("72219");
    }

    [Fact]
    public async Task GetMetadata_Unknown_Null()
    {
        (await Client().GetMetadataAsync("999", Token)).ShouldBeNull();
    }

    [Fact]
    public async Task RefreshMetadata_Puts()
    {
        _handler.Answer(HttpMethod.Put, "/library/metadata/1864/refresh", HttpStatusCode.OK);

        await Client().RefreshMetadataAsync("1864", Token);

        _handler.Requests.ShouldHaveSingleItem().Method.ShouldBe(HttpMethod.Put);
    }

    [Fact]
    public async Task Search_ReadsItemsAndTags()
    {
        var hubs = await Client().SearchAsync("star", limit: 3, cancellationToken: Token);

        var found = hubs.Where(h => h.Items.Count > 0).ToList();
        found.Select(h => (h.HubIdentifier, h.Size)).ShouldBe([("movie", 3), ("collection", 1), ("actor", 3)]);
        found[0].Items.Select(i => i.Title).ShouldBe(["Stargate Extended", "Rogue One A Star Wars Story", "Fist Of The North Star"]);
        found[0].Items[0].RatingKey.ShouldBe("2670");
        var collection = found[1].Items.ShouldHaveSingleItem();
        (collection.Type, collection.Title, collection.Key)
            .ShouldBe(("tag", "Starship Troopers Collection", "/library/sections/1/all?collection=47054"));
        found[2].Items.Select(i => i.Title).ShouldBe(["Koo Stark", "David Starwalt", "Yiren Stark"]);
    }

    [Fact]
    public async Task Search_InOneSectionWithLimit()
    {
        var hubs = await Client().SearchAsync("angry", 1, 2, Token);

        hubs.Single(h => h.HubIdentifier == "movie").Items.Select(i => i.Title).ShouldBe(["12 Angry Men", "Drive Angry"]);
    }

    [Fact]
    public async Task Search_EncodesTheQuery()
    {
        _handler.Answer(HttpMethod.Get, "/hubs/search?query=dracula%201931", HttpStatusCode.OK, """{"MediaContainer":{"size":0}}""");

        (await Client().SearchAsync("dracula 1931", cancellationToken: Token)).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("1", true)]
    [InlineData("0", false)]
    [InlineData("true", true)]
    [InlineData("\"1\"", true)]
    [InlineData("\"false\"", false)]
    public async Task Flags_AreReadFromBooleansNumbersAndStrings(string json, bool expected)
    {
        _handler.Answer(HttpMethod.Get, "/library/sections/all", HttpStatusCode.OK,
            $$$"""{"MediaContainer":{"Directory":[{"key":"1","type":"movie","title":"Movies","hidden":{{{json}}}}]}}""");

        (await Client().GetLibrarySectionsAsync(Token)).ShouldHaveSingleItem().Hidden.ShouldBe(expected);
    }

    [Fact]
    public async Task Unauthorized_ThrowsWithoutTheToken()
    {
        _handler.Answer(HttpMethod.Get, "/library/sections/all", HttpStatusCode.Unauthorized);

        var error = await Should.ThrowAsync<PlexException>(() => Client().GetLibrarySectionsAsync(Token));

        error.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        error.Message.ShouldContain("token was refused");
        error.Message.ShouldNotContain("test-token");
    }

    [Fact]
    public async Task InvalidJson_Throws()
    {
        _handler.Answer(HttpMethod.Get, "/identity", HttpStatusCode.OK, "<MediaContainer/>");

        await Should.ThrowAsync<PlexException>(() => Client().GetIdentityAsync(Token));
    }

    [Theory]
    [InlineData("addedAt", "253402300800")]
    [InlineData("addedAt", "9223372036854775807")]
    [InlineData("addedAt", "\"253402300800\"")]
    [InlineData("duration", "9223372036854775807")]
    [InlineData("duration", "\"9223372036854775807\"")]
    [InlineData("duration", "-9223372036854775808")]
    public async Task GetMetadata_ConversionOverflow_ThrowsPlexException(string field, string value)
    {
        _handler.Answer(HttpMethod.Get, "/library/metadata/1", HttpStatusCode.OK,
            $$$"""{"MediaContainer":{"Metadata":[{"{{{field}}}":{{{value}}}}]}}""");

        var error = await Should.ThrowAsync<PlexException>(() => Client().GetMetadataAsync("1", Token));

        error.InnerException.ShouldBeOfType<System.Text.Json.JsonException>();
    }

    [Theory]
    [InlineData("253402300799", "922337203685477", false)]
    [InlineData("0", "0", true)]
    public async Task GetMetadata_ConversionBoundary_IsRead(string timestamp, string duration, bool missingTime)
    {
        _handler.Answer(HttpMethod.Get, "/library/metadata/1", HttpStatusCode.OK,
            $$$"""{"MediaContainer":{"Metadata":[{"addedAt":{{{timestamp}}},"duration":{{{duration}}}}]}}""");

        var item = await Client().GetMetadataAsync("1", Token);

        item.ShouldNotBeNull();
        (item.AddedAt is null).ShouldBe(missingTime);
        item.Duration.ShouldNotBeNull();
    }
}
