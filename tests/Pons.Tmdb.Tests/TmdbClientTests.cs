using System.Net;
using Microsoft.Extensions.Options;

namespace Pons.Tmdb.Tests;

public sealed class TmdbClientTests
{
    private readonly RecordedTmdbHandler _handler = new RecordedTmdbHandler()
        .Route("/3/search/movie?query=Dracula&year=1931&include_adult=false", "search-movie-dracula-1931.json")
        .Route("/3/search/movie?query=Zzqx&include_adult=false", "search-movie-nothing.json")
        .Route("/3/search/tv?query=Breaking%20Bad&first_air_date_year=2008&include_adult=false",
            "search-tv-breaking-bad-2008.json")
        .Route("/3/find/tt0021814?external_source=imdb_id", "find-imdb-tt0021814.json")
        .Route("/3/find/81189?external_source=tvdb_id", "find-tvdb-81189.json")
        .Route("/3/movie/138?append_to_response=external_ids", "movie-138.json")
        .Route("/3/tv/1396?append_to_response=external_ids", "tv-1396.json")
        .Route("/3/tv/1396/season/5/episode/14", "tv-1396-season-5-episode-14.json")
        .Route("/3/search/movie?query=Dracula&include_adult=false&page=2", "search-movie-dracula-page-2.json")
        .Route("/3/tv/1396/season/5", "tv-1396-season-5.json")
        .Route("/3/movie/138/images", "movie-138-images.json")
        .Route("/3/tv/1396/images", "tv-1396-images.json")
        .Route("/3/genre/movie/list?language=es-MX", "genre-movie-list-es-MX.json")
        .Route("/3/genre/tv/list", "genre-tv-list.json")
        .Route("/3/configuration", "configuration.json")
        .Route("/3/movie/138/credits", "movie-138-credits.json")
        .Route("/3/movie/138/external_ids", "movie-138-external-ids.json")
        .Route("/3/movie/138/alternative_titles", "movie-138-alternative-titles.json")
        .Route("/3/movie/138/translations", "movie-138-translations.json")
        .Route("/3/movie/138/release_dates", "movie-138-release-dates.json")
        .Route("/3/tv/1396/credits", "tv-1396-credits.json")
        .Route("/3/tv/1396/external_ids", "tv-1396-external-ids.json")
        .Route("/3/tv/1396/alternative_titles", "tv-1396-alternative-titles.json")
        .Route("/3/tv/1396/translations", "tv-1396-translations.json")
        .Route("/3/tv/1396/content_ratings", "tv-1396-content-ratings.json")
        .Route("/3/movie/138?append_to_response=external_ids%2Ccredits%2Cimages%2Calternative_titles%2Ctranslations%2Crelease_dates" +
            "&include_image_language=es%2Cen%2Cnull&language=es-MX", "movie-138-everything-es-MX.json")
        .Route("/3/tv/1396?append_to_response=external_ids%2Ccredits%2Cimages%2Calternative_titles%2Ctranslations%2Ccontent_ratings",
            "tv-1396-everything.json");

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task BaseAddress_WithoutTrailingSlash_PreservesTheApiPath()
    {
        var client = new TmdbClient(new HttpClient(_handler), Options.Create(new TmdbOptions
        {
            AccessToken = "token",
            BaseAddress = new Uri("https://api.themoviedb.org/3"),
        }));

        (await client.GetMovieAsync(138, Token)).ShouldNotBeNull();
        _handler.Requests.ShouldHaveSingleItem().RequestUri!.AbsolutePath.ShouldBe("/3/movie/138");
    }

    private TmdbClient Client(string? language = null) =>
        new(new HttpClient(_handler), Options.Create(new TmdbOptions { AccessToken = "test-token", Language = language }));

    [Fact]
    public async Task SearchMovies_SendsBearerTokenAndReadsResults()
    {
        var page = await Client().SearchMoviesAsync("Dracula", 1931, cancellationToken: Token);

        page.Results.Select(r => (r.Id, r.Title, r.ReleaseDate)).ShouldBe(
        [
            (138, "Dracula", "1931-02-12"), (39259, "Drácula", "1931-03-01"), (653, "Nosferatu", "1922-02-16"),
        ]);
        var request = _handler.Requests.ShouldHaveSingleItem();
        request.Headers.Authorization!.Scheme.ShouldBe("Bearer");
        request.Headers.Authorization.Parameter.ShouldBe("test-token");
        request.RequestUri!.Host.ShouldBe("api.themoviedb.org");
    }

    [Fact]
    public async Task SearchMovies_Nothing_EmptyPage()
    {
        (await Client().SearchMoviesAsync("Zzqx", cancellationToken: Token)).Results.ShouldBeEmpty();
    }

    [Fact]
    public async Task Language_IsSentWhenSet()
    {
        await Client("es-MX").SearchMoviesAsync("Zzqx", cancellationToken: Token);

        _handler.Requests.ShouldHaveSingleItem().RequestUri!.Query.ShouldEndWith("&language=es-MX");
    }

    [Fact]
    public async Task GetMovie_ReadsImdbId()
    {
        var movie = await Client().GetMovieAsync(138, Token);

        movie.ShouldNotBeNull();
        (movie.Title, movie.ReleaseDate, movie.ImdbId, movie.ExternalIds!.ImdbId)
            .ShouldBe(("Dracula", "1931-02-12", "tt0021814", "tt0021814"));
        movie.Runtime.ShouldBe(74);
    }

    [Fact]
    public async Task GetMovie_Unknown_Null()
    {
        (await Client().GetMovieAsync(999999999, Token)).ShouldBeNull();
    }

    [Fact]
    public async Task GetTv_ReadsTvdbId()
    {
        var tv = await Client().GetTvAsync(1396, Token);

        (tv!.Name, tv.FirstAirDate, tv.ExternalIds!.TvdbId, tv.ExternalIds.ImdbId)
            .ShouldBe(("Breaking Bad", "2008-01-20", (int?)81189, "tt0903747"));
    }

    [Fact]
    public async Task GetEpisode_ReadsTitle()
    {
        var episode = await Client().GetEpisodeAsync(1396, 5, 14, Token);

        (episode!.Name, episode.SeasonNumber, episode.EpisodeNumber).ShouldBe(("Ozymandias", 5, 14));
    }

    [Fact]
    public async Task Find_ByTvdbId_ReadsSeries()
    {
        var found = await Client().FindAsync("81189", "tvdb_id", Token);

        found.MovieResults.ShouldBeEmpty();
        found.TvResults.ShouldHaveSingleItem().Id.ShouldBe(1396);
    }

    [Fact]
    public async Task Unauthorized_ThrowsWithTheTmdbMessage()
    {
        _handler.ForcedStatus = HttpStatusCode.Unauthorized;

        var error = await Should.ThrowAsync<TmdbException>(() => Client().GetMovieAsync(138, Token));

        error.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        error.Message.ShouldContain("Invalid API key.");
        error.Message.ShouldNotContain("test-token");
    }

    [Fact]
    public async Task SearchMovies_ReadsArtAndPaging()
    {
        var first = await Client().SearchMoviesAsync("Dracula", 1931, cancellationToken: Token);
        var second = await Client().SearchMoviesAsync("Dracula", page: 2, cancellationToken: Token);

        var dracula = first.Results[0];
        (dracula.PosterPath, dracula.OriginalLanguage).ShouldBe(("/ueVSPt7vAba0XScHWTDWS5tNxYX.jpg", "en"));
        dracula.GenreIds.ShouldBe([27]);
        _handler.Requests[0].RequestUri!.Query.ShouldNotContain("page=");
        (second.Page, second.TotalPages, second.TotalResults).ShouldBe((2, 21, 409));
        second.Results.Count.ShouldBe(20);
    }

    [Fact]
    public async Task Search_PageBelowOne_Throws()
    {
        await Should.ThrowAsync<ArgumentOutOfRangeException>(() =>
            Client().SearchTvAsync("Breaking Bad", page: 0, cancellationToken: Token));
    }

    [Fact]
    public async Task GetMovie_ReadsDescriptionGenresAndCollection()
    {
        var movie = (await Client().GetMovieAsync(138, Token))!;

        movie.Overview.ShouldStartWith("A British estate agent travels to Transylvania");
        movie.Genres.ShouldHaveSingleItem().Name.ShouldBe("Horror");
        (movie.Status, movie.PosterPath).ShouldBe(("Released", "/ueVSPt7vAba0XScHWTDWS5tNxYX.jpg"));
        movie.BelongsToCollection!.Id.ShouldBe(221539);
        movie.ExternalIds!.WikidataId.ShouldBe("Q279378");
    }

    [Fact]
    public async Task GetTv_ReadsSeasonsAndCounts()
    {
        var tv = (await Client().GetTvAsync(1396, Token))!;

        (tv.NumberOfSeasons, tv.NumberOfEpisodes, tv.Status, tv.InProduction).ShouldBe((5, 62, "Ended", false));
        tv.Seasons.Count.ShouldBe(6);
        (tv.Seasons[0].Name, tv.Seasons[0].SeasonNumber).ShouldBe(("Specials", 0));
        tv.Genres.Select(g => g.Name).ShouldBe(["Drama", "Crime"]);
    }

    [Fact]
    public async Task GetEpisode_ReadsRuntimeAndStill()
    {
        var episode = (await Client().GetEpisodeAsync(1396, 5, 14, Token))!;

        (episode.Runtime, episode.StillPath).ShouldBe(((int?)48, "/k80r5JYO4LLrPJbWDXmlg7IxRMI.jpg"));
    }

    [Fact]
    public async Task GetSeason_ReadsEveryEpisode()
    {
        var season = await Client().GetSeasonAsync(1396, 5, Token);

        season.ShouldNotBeNull();
        (season.Name, season.SeasonNumber, season.PosterPath)
            .ShouldBe(("Season 5", 5, "/r3z70vunihrAkjILQKWHX0G2xzO.jpg"));
        season.Episodes.Count.ShouldBe(16);
        season.Episodes.Select(e => e.EpisodeNumber).ShouldBe(Enumerable.Range(1, 16));
        (season.Episodes[13].Name, season.Episodes[13].Runtime).ShouldBe(("Ozymandias", (int?)48));
    }

    [Fact]
    public async Task GetSeason_Unknown_Null()
    {
        (await Client().GetSeasonAsync(1396, 99, Token)).ShouldBeNull();
    }

    [Fact]
    public async Task GetImages_AreInEveryLanguageWhateverTheLanguageSetting()
    {
        var movie = await Client("es-MX").GetMovieImagesAsync(138, Token);
        var tv = await Client("es-MX").GetTvImagesAsync(1396, Token);

        (movie!.Posters.Count, movie.Backdrops.Count, movie.Logos.Count).ShouldBe((96, 43, 4));
        var poster = movie.Posters[0];
        (poster.FilePath, poster.Language, poster.Width, poster.Height).ShouldBe(("/ueVSPt7vAba0XScHWTDWS5tNxYX.jpg", "en", 2000, 3000));
        movie.Posters.Count(p => p.Language is null).ShouldBe(7);
        tv!.Posters.Count.ShouldBe(152);
        _handler.Requests.ShouldAllBe(r => r.RequestUri!.Query == "");
    }

    [Fact]
    public async Task GetGenres_AreNamedInTheLanguage()
    {
        var movie = await Client("es-MX").GetMovieGenresAsync(Token);
        var tv = await Client().GetTvGenresAsync(Token);

        movie.Take(3).Select(g => (g.Id, g.Name)).ShouldBe([(28, "Acción"), (12, "Aventura"), (16, "Animación")]);
        tv.Count.ShouldBe(16);
        tv[0].Name.ShouldBe("Action & Adventure");
    }

    [Fact]
    public async Task GetConfiguration_BuildsImageAddresses()
    {
        var images = (await Client("es-MX").GetConfigurationAsync(Token)).Images;

        images.PosterSizes.ShouldContain("w500");
        images.ImageUrl("/ueVSPt7vAba0XScHWTDWS5tNxYX.jpg", "w500").AbsoluteUri
            .ShouldBe("https://image.tmdb.org/t/p/w500/ueVSPt7vAba0XScHWTDWS5tNxYX.jpg");
        images.ImageUrl("/ueVSPt7vAba0XScHWTDWS5tNxYX.jpg").AbsoluteUri
            .ShouldBe("https://image.tmdb.org/t/p/original/ueVSPt7vAba0XScHWTDWS5tNxYX.jpg");
        _handler.Requests.ShouldHaveSingleItem().RequestUri!.Query.ShouldBe("");
    }

    [Fact]
    public void ImageUrl_WithoutBaseAddress_Throws()
    {
        Should.Throw<InvalidOperationException>(() => new TmdbImageConfiguration().ImageUrl("/a.jpg"));
    }

    [Fact]
    public async Task GetMovie_WithEveryExtra_BringsThemInOneRequest()
    {
        const TmdbMovieExtras all = TmdbMovieExtras.Credits | TmdbMovieExtras.Images | TmdbMovieExtras.AlternativeTitles |
                                    TmdbMovieExtras.Translations | TmdbMovieExtras.ReleaseDates;

        var movie = (await Client("es-MX").GetMovieAsync(138, all, Token))!;

        movie.Title.ShouldBe("Drácula");
        movie.Credits!.Cast.Count.ShouldBe(27);
        movie.Images!.Posters.Count.ShouldBe(81);
        movie.Images.Posters.ShouldAllBe(p => p.Language == null || p.Language == "es" || p.Language == "en");
        movie.AlternativeTitles!.Titles.Count.ShouldBe(24);
        movie.Translations!.Translations.Count.ShouldBe(28);
        movie.ReleaseDates!.CertificationFor("US").ShouldBe("NR");
        movie.ExternalIds!.ImdbId.ShouldBe("tt0021814");
        _handler.Requests.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task GetMovie_WithoutExtras_LeavesThemNull()
    {
        var movie = (await Client().GetMovieAsync(138, Token))!;

        (movie.Credits, movie.Images, movie.AlternativeTitles, movie.Translations, movie.ReleaseDates)
            .ShouldBe((null, null, null, null, null));
    }

    [Fact]
    public async Task GetTv_WithEveryExtra_ReadsTheSeriesShapes()
    {
        const TmdbTvExtras all = TmdbTvExtras.Credits | TmdbTvExtras.Images | TmdbTvExtras.AlternativeTitles |
                                 TmdbTvExtras.Translations | TmdbTvExtras.ContentRatings;

        var tv = (await Client().GetTvAsync(1396, all, Token))!;

        tv.Credits!.Cast.Count.ShouldBe(8);
        tv.Images!.Posters.Count.ShouldBe(152);
        tv.AlternativeTitles!.Titles.Count.ShouldBe(24); // listed under "results" for series
        tv.ContentRatings!.RatingFor("us").ShouldBe("TV-MA");
        tv.Translations!.Translations.ShouldContain(t => t.Language == "es" && t.Country == "ES");
        tv.ExternalIds!.TvdbId.ShouldBe(81189);
    }

    [Fact]
    public async Task GetCredits_ReadsCastAndCrew()
    {
        var movie = (await Client().GetMovieCreditsAsync(138, Token))!;
        var tv = (await Client().GetTvCreditsAsync(1396, Token))!;

        (movie.Cast[0].Name, movie.Cast[0].Character, movie.Cast[0].Order).ShouldBe(("Bela Lugosi", "Count Dracula", 0));
        movie.Crew.Where(c => c.Job == "Director").Select(c => c.Name).ShouldBe(["Tod Browning"]);
        movie.Crew.Count.ShouldBe(51);
        (tv.Cast[1].Name, tv.Cast[1].Character).ShouldBe(("Aaron Paul", "Jesse Pinkman"));
    }

    [Fact]
    public async Task GetExternalIds_ReadsEveryCatalog()
    {
        var movie = (await Client("es-MX").GetMovieExternalIdsAsync(138, Token))!;
        var tv = (await Client().GetTvExternalIdsAsync(1396, Token))!;

        (movie.ImdbId, movie.WikidataId, movie.FacebookId).ShouldBe(("tt0021814", "Q279378", null));
        (tv.ImdbId, tv.TvdbId, tv.WikidataId, tv.InstagramId).ShouldBe(("tt0903747", (int?)81189, "Q1079", "breakingbad"));
        _handler.Requests.ShouldAllBe(r => r.RequestUri!.Query == "");
    }

    [Fact]
    public async Task GetAlternativeTitles_ReadsMoviesAndSeries()
    {
        var movie = (await Client().GetMovieAlternativeTitlesAsync(138, Token))!;
        var tv = (await Client().GetTvAlternativeTitlesAsync(1396, Token))!;

        movie.Titles.Single(t => t.Country == "MX").Title.ShouldBe("Drácula");
        tv.Titles.ShouldContain(t => t.Country == "BR" && t.Title == "Breaking Bad: A Química do Mal");
    }

    [Fact]
    public async Task GetTranslations_ReadsTitlesAndSynopses()
    {
        var movie = (await Client().GetMovieTranslationsAsync(138, Token))!;
        var tv = (await Client().GetTvTranslationsAsync(1396, Token))!;

        var mexican = movie.Translations.Single(t => t is { Language: "es", Country: "MX" });
        (mexican.Data.Title, mexican.EnglishName).ShouldBe(("Drácula", "Spanish"));
        tv.Translations.Single(t => t is { Language: "es", Country: "ES" }).Data.Tagline.ShouldBe("Recuerda mi nombre");
    }

    [Fact]
    public async Task GetReleaseDates_GivesTheTheatricalCertification()
    {
        var dates = (await Client().GetMovieReleaseDatesAsync(138, Token))!;

        dates.CertificationFor("US").ShouldBe("NR");
        dates.CertificationFor("PT").ShouldBe("M/14");
        dates.CertificationFor("FR").ShouldBeNull();
        dates.CertificationFor("XX").ShouldBeNull();
        var us = dates.Results.Single(r => r.Country == "US").ReleaseDates;
        (us[0].Type, us[0].Note, us[0].ReleaseDate)
            .ShouldBe((TmdbReleaseType.Premiere, "Asheville, North Carolina", new DateTimeOffset(1931, 2, 9, 0, 0, 0, TimeSpan.Zero)));
    }

    [Fact]
    public async Task GetContentRatings_ByCountry()
    {
        var ratings = (await Client().GetTvContentRatingsAsync(1396, Token))!;

        (ratings.RatingFor("US"), ratings.RatingFor("DE"), ratings.RatingFor("XX")).ShouldBe(("TV-MA", "16", null));
    }
}
