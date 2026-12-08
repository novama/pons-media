using System.Net;
using Pons.OpenSubtitles.Http;

namespace Pons.OpenSubtitles.Tests;

public sealed class OpenSubtitlesClientTests : IDisposable
{
    private const string Api = "https://api.opensubtitles.com/api/v1/";
    private const string DraculaSearch = Api + "subtitles?languages=en,es&tmdb_id=138";

    private readonly RecordedOpenSubtitlesHandler _handler = new();
    private OpenSubtitlesClient? _client;

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static SubtitleSearch Dracula => new() { Languages = ["es", "EN"], TmdbId = 138 };

    public void Dispose() => _client?.Dispose();

    private OpenSubtitlesClient Client(bool account = false)
    {
        var options = new OpenSubtitlesOptions
        {
            ApiKey = "test-key",
            UserAgent = "PonsTests v1.0",
            Username = account ? "someone" : null,
            Password = account ? "secret" : null,
            MinRequestInterval = TimeSpan.Zero,
        };
        _client = new OpenSubtitlesClient(() => new HttpClient(_handler, disposeHandler: false), options, TimeProvider.System);
        return _client;
    }

    [Fact]
    public async Task Search_WithoutAccount_SendsTheKeyAndAgentAndReadsTheResults()
    {
        _handler.Route(HttpMethod.Get, DraculaSearch, "subtitles-dracula.json");

        var page = await Client().SearchAsync(Dracula, Token);

        page.TotalCount.ShouldBe(2);
        page.Data.Select(s => (s.Attributes.Language, s.Attributes.Files[0].FileId)).ShouldBe([("es", 9001), ("en", 9002)]);
        var spanish = page.Data[0].Attributes;
        (spanish.MoviehashMatch, spanish.FromTrusted, spanish.Fps, spanish.HearingImpaired).ShouldBe((true, true, 23.976, false));
        spanish.FeatureDetails!.ImdbId.ShouldBe(21814);
        page.Data[1].Attributes.MoviehashMatch.ShouldBeNull();

        var request = _handler.Requests.ShouldHaveSingleItem();
        request.Headers["Api-Key"].ShouldBe("test-key");
        request.Headers["User-Agent"].ShouldBe("PonsTests v1.0");
        request.Headers.ShouldNotContainKey("Authorization");
    }

    [Fact]
    public async Task Search_RecordedLiveAnswer_IsRead()
    {
        var uri = Api + "subtitles?languages=ea,en,es,sp&tmdb_id=138";
        _handler.Route(HttpMethod.Get, uri, "subtitles-dracula-live.json");
        var search = new SubtitleSearch { Languages = ["es", "en", "ea", "sp"], TmdbId = 138 };

        var page = await Client().SearchAsync(search, Token);

        page.TotalCount.ShouldBe(26);
        page.Data.Count.ShouldBe(26);
        page.Data.Select(s => s.Attributes.Language).Distinct().Order().ShouldBe(["en", "es"]);
        page.Data.ShouldAllBe(s => s.Attributes.FeatureDetails!.TmdbId == 138 && s.Attributes.Files.Count > 0);
        page.Data.ShouldContain(s => s.Attributes.Files.Count > 1); // a release on two files
    }

    [Fact]
    public async Task Search_WithAccount_LogsInOnceAndSendsTheToken()
    {
        _handler.Route(HttpMethod.Post, Api + "login", "login.json")
            .Route(HttpMethod.Get, DraculaSearch, "subtitles-dracula.json");
        var client = Client(account: true);

        await client.SearchAsync(Dracula, Token);
        await client.SearchAsync(Dracula, Token);

        _handler.Requests.Select(r => r.Method.Method).ShouldBe(["POST", "GET", "GET"]);
        _handler.Requests[0].Body.ShouldBe("""{"username":"someone","password":"secret"}""");
        _handler.Requests[1].Headers["Authorization"].ShouldBe("Bearer test-jwt");
        client.User!.AllowedDownloads.ShouldBe(20);
    }

    [Fact]
    public async Task Login_ToAVipAccount_SendsLaterRequestsToTheAddressItReturns()
    {
        _handler.Route(HttpMethod.Post, Api + "login", "login-vip.json")
            .Route(HttpMethod.Get, "https://vip-api.opensubtitles.com/api/v1/subtitles?languages=en,es&tmdb_id=138",
                "subtitles-dracula.json");

        var page = await Client(account: true).SearchAsync(Dracula, Token);

        page.TotalCount.ShouldBe(2);
        _handler.Requests[1].Uri.Host.ShouldBe("vip-api.opensubtitles.com");
    }

    [Fact]
    public async Task Login_Refused_IsNotTriedAgain()
    {
        _handler.Answer(HttpMethod.Post, Api + "login", HttpStatusCode.Unauthorized, """{"message":"Error, invalid username/password","status":401}""");
        var client = Client(account: true);

        var first = await Should.ThrowAsync<OpenSubtitlesException>(() => client.SearchAsync(Dracula, Token));
        var second = await Should.ThrowAsync<OpenSubtitlesException>(() => client.SearchAsync(Dracula, Token));

        first.LoginRefused.ShouldBeTrue();
        second.LoginRefused.ShouldBeTrue();
        first.Message.ShouldNotContain("secret");
        _handler.Requests.Count.ShouldBe(1);
    }

    [Fact]
    public async Task TokenRefused_LogsInAgainOnce()
    {
        _handler.Route(HttpMethod.Post, Api + "login", "login.json")
            .Answer(HttpMethod.Get, DraculaSearch, HttpStatusCode.Unauthorized, """{"message":"token expired"}""")
            .Route(HttpMethod.Get, DraculaSearch, "subtitles-dracula.json");

        var page = await Client(account: true).SearchAsync(Dracula, Token);

        page.TotalCount.ShouldBe(2);
        _handler.Requests.Select(r => r.Method.Method).ShouldBe(["POST", "GET", "POST", "GET"]);
    }

    [Fact]
    public async Task GetDownload_PostsTheFileIdAndReadsTheQuota()
    {
        _handler.Route(HttpMethod.Post, Api + "download", "download.json");

        var download = await Client().GetDownloadAsync(9001, Token);

        _handler.Requests.ShouldHaveSingleItem().Body.ShouldBe("""{"file_id":9001}""");
        download.Link.Host.ShouldBe("www.opensubtitles.com");
        (download.Requests, download.Remaining).ShouldBe((3, 17));
        download.ResetTimeUtc.ShouldBe(new DateTimeOffset(2026, 12, 8, 13, 3, 15, TimeSpan.Zero));
    }

    [Fact]
    public async Task GetDownload_QuotaUsedUp_SaysWhenItIsRenewed()
    {
        _handler.Route(HttpMethod.Post, Api + "download", "quota-used-up.json", HttpStatusCode.NotAcceptable);

        var error = await Should.ThrowAsync<OpenSubtitlesException>(() => Client().GetDownloadAsync(9001, Token));

        error.QuotaExceeded.ShouldBeTrue();
        error.QuotaResetsAt.ShouldBe(new DateTimeOffset(2026, 12, 8, 13, 3, 15, TimeSpan.Zero));
        error.StatusCode.ShouldBe(HttpStatusCode.NotAcceptable);
    }

    [Fact]
    public async Task OtherError_IsNotTakenForTheQuota()
    {
        _handler.Answer(HttpMethod.Get, DraculaSearch, HttpStatusCode.BadRequest, """{"errors":["bad request"],"status":400}""");

        var error = await Should.ThrowAsync<OpenSubtitlesException>(() => Client().SearchAsync(Dracula, Token));

        error.QuotaExceeded.ShouldBeFalse();
        error.Message.ShouldContain("bad request");
    }

    [Fact]
    public async Task DownloadFile_FetchesTheLinkWithoutTheKey()
    {
        var link = "https://www.opensubtitles.com/download/ABCDEF/subfile/Dracula.1931.1080p.BluRay.x264.srt";
        _handler.Answer(HttpMethod.Get, link, HttpStatusCode.OK, "1\n00:00:01,000 --> 00:00:02,000\nHola\n");

        var bytes = await Client().DownloadFileAsync(
            new SubtitleDownload { Link = new Uri(link), FileName = "Dracula.srt", Requests = 1, Remaining = 19 }, Token);

        System.Text.Encoding.UTF8.GetString(bytes).ShouldContain("Hola");
        _handler.Requests.ShouldHaveSingleItem().Headers.ShouldNotContainKey("Api-Key");
    }

    [Theory]
    [InlineData(null, "https://api.opensubtitles.com/api/v1/")]
    [InlineData("vip-api.opensubtitles.com", "https://vip-api.opensubtitles.com/api/v1/")]
    [InlineData("https://vip-api.opensubtitles.com", "https://vip-api.opensubtitles.com/api/v1/")]
    [InlineData("https://vip-api.opensubtitles.com/api/v1", "https://vip-api.opensubtitles.com/api/v1/")]
    public void ResolveBaseAddress_AcceptsAHostOrAnAddress(string? baseUrl, string expected) =>
        OpenSubtitlesSession.ResolveBaseAddress(baseUrl, new Uri(Api)).AbsoluteUri.ShouldBe(expected);

    [Fact]
    public async Task Logout_DestroysTheTokenAndTheNextRequestLogsInAgain()
    {
        _handler.Route(HttpMethod.Post, Api + "login", "login.json")
            .Route(HttpMethod.Get, DraculaSearch, "subtitles-dracula.json")
            .Route(HttpMethod.Delete, Api + "logout", "logout.json");
        var client = Client(account: true);

        await client.SearchAsync(Dracula, Token);
        await client.LogoutAsync(Token);
        client.User.ShouldBeNull();
        await client.SearchAsync(Dracula, Token);

        _handler.Requests.Select(r => r.Method.Method).ShouldBe(["POST", "GET", "DELETE", "POST", "GET"]);
        _handler.Requests[2].Headers["Authorization"].ShouldBe("Bearer test-jwt");
    }

    [Fact]
    public async Task Logout_WithoutSession_SendsNothing()
    {
        await Client(account: true).LogoutAsync(Token);

        _handler.Requests.ShouldBeEmpty();
    }

    [Fact]
    public async Task Logout_ExpiredToken_IsDone()
    {
        _handler.Route(HttpMethod.Post, Api + "login", "login.json")
            .Answer(HttpMethod.Delete, Api + "logout", HttpStatusCode.Unauthorized, """{"message":"invalid token"}""");
        var client = Client(account: true);
        await client.LoginAsync(Token);

        await client.LogoutAsync(Token);

        client.User.ShouldBeNull();
    }

    [Fact]
    public async Task GetUserInfo_ReadsTheQuotaWithoutADownload()
    {
        _handler.Route(HttpMethod.Post, Api + "login", "login-vip.json")
            .Route(HttpMethod.Get, "https://vip-api.opensubtitles.com/api/v1/infos/user", "infos-user.json");

        var info = await Client(account: true).GetUserInfoAsync(Token);

        (info.Vip, info.Level, info.AllowedDownloads, info.DownloadsCount, info.RemainingDownloads)
            .ShouldBe((true, "VIP Member", 1000, 4, 996));
        info.ResetTimeUtc.ShouldBe(new DateTimeOffset(2026, 12, 8, 23, 59, 59, TimeSpan.Zero));
        _handler.Requests.ShouldNotContain(r => r.Uri.AbsolutePath.EndsWith("/download", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GetLanguages_ReadsTheCodes()
    {
        _handler.Route(HttpMethod.Get, Api + "infos/languages", "infos-languages.json");

        var languages = await Client().GetLanguagesAsync(Token);

        languages.Count.ShouldBe(105);
        languages.Single(l => l.LanguageCode == "ea").LanguageName.ShouldBe("Spanish (LA)");
        languages.ShouldContain(l => l.LanguageCode == "pt-br");
    }

    [Fact]
    public async Task SearchFeatures_ByTitleAndYear_ReadsIdsAndCounts()
    {
        _handler.Route(HttpMethod.Get, Api + "features?query=dracula&year=1931", "features-dracula-1931.json");

        var features = await Client().SearchFeaturesAsync(new FeatureSearch { Query = " Dracula ", Year = 1931 }, Token);

        features.Count.ShouldBe(3);
        var dracula = features[0].Attributes;
        (features[0].Id, dracula.FeatureType, dracula.OriginalTitle, dracula.Year, dracula.ImdbId, dracula.TmdbId)
            .ShouldBe(("530075", "Movie", "Dracula", (int?)1931, (int?)21814, (int?)138));
        dracula.SubtitlesCounts["en"].ShouldBe(19);
        dracula.TitleAka.ShouldContain("Drácula");
        features[2].Attributes.FeatureType.ShouldBe("Episode");
    }

    [Fact]
    public async Task SearchFeatures_WithNothingToSearchBy_Throws()
    {
        await Should.ThrowAsync<ArgumentException>(() => Client().SearchFeaturesAsync(new FeatureSearch { Year = 1931 }, Token));
    }

    [Fact]
    public async Task SearchFeatures_EmptyYear_IsNull()
    {
        _handler.Answer(HttpMethod.Get, Api + "features?query=x", HttpStatusCode.OK,
            """{"data":[{"id":"1","type":"feature","attributes":{"title":"x","year":"","feature_type":"Movie"}}]}""");

        var features = await Client().SearchFeaturesAsync(new FeatureSearch { Query = "x" }, Token);

        features.ShouldHaveSingleItem().Attributes.Year.ShouldBeNull();
    }

    [Fact]
    public async Task SearchFeatures_Series_ReadsSeasonsAndEpisodes()
    {
        _handler.Route(HttpMethod.Get, Api + "features?query=breaking%20bad&type=tvshow", "features-breaking-bad-tvshow.json");

        var features = await Client().SearchFeaturesAsync(new FeatureSearch { Query = "Breaking Bad", Type = "tvshow" }, Token);

        var series = features[0].Attributes;
        (series.OriginalTitle, series.TmdbId).ShouldBe(("Breaking Bad", (int?)1396));
        var pilot = series.Seasons.Single(s => s.SeasonNumber == 1).Episodes[0];
        (pilot.EpisodeNumber, pilot.Title, pilot.FeatureImdbId).ShouldBe((1, "Pilot", (int?)959621));
    }

    [Fact]
    public async Task GuessFileName_Episode()
    {
        _handler.Route(HttpMethod.Get, Api + "utilities/guessit?filename=Breaking.Bad.S05E14.720p.HDTV.x264-EVOLVE.mkv",
            "guessit-breaking-bad-s05e14.json");

        var guess = await Client().GuessFileNameAsync("Breaking.Bad.S05E14.720p.HDTV.x264-EVOLVE.mkv", Token);

        (guess.Title, guess.Type, guess.Season, guess.Episode, guess.ScreenSize, guess.Source, guess.ReleaseGroup)
            .ShouldBe(("Breaking Bad", "episode", (int?)5, (int?)14, "720p", "HDTV", "EVOLVE"));
        guess.Year.ShouldBeNull();
    }

    [Fact]
    public async Task GuessFileName_Movie_EscapesTheName()
    {
        _handler.Route(HttpMethod.Get, Api + "utilities/guessit?filename=the%20matrix%201999.mkv", "guessit-the-matrix-1999.json");

        var guess = await Client().GuessFileNameAsync("the matrix 1999.mkv", Token);

        (guess.Title, guess.Year, guess.Type, guess.VideoCodec).ShouldBe(("the matrix", (int?)1999, "movie", "H.264"));
        guess.Other.ShouldBeEmpty();
    }

    [Fact]
    public async Task GuessFileName_ListsAreRead()
    {
        _handler.Answer(HttpMethod.Get, Api + "utilities/guessit?filename=x.mkv", HttpStatusCode.OK,
            """{"title":"x","season":1,"episode":[1,2],"other":["Proper","Remux"],"audio_codec":["Dolby Digital","DTS"]}""");

        var guess = await Client().GuessFileNameAsync("x.mkv", Token);

        guess.Episode.ShouldBe(1);
        guess.Other.ShouldBe(["Proper", "Remux"]);
        guess.AudioCodec.ShouldBe("Dolby Digital, DTS");
    }
}
