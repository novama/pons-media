using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Pons.Tmdb.Serialization;

namespace Pons.Tmdb.Tests;

public sealed class TmdbV3ContractTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public void ClientInterface_ExposesOnlyCatalogReadOperations()
    {
        var methods = typeof(ITmdbClient).GetMethods();

        methods.ShouldNotBeEmpty();
        methods.ShouldAllBe(method =>
            method.Name.StartsWith("Get", StringComparison.Ordinal) ||
            method.Name.StartsWith("Search", StringComparison.Ordinal) ||
            method.Name.StartsWith("Discover", StringComparison.Ordinal) ||
            method.Name.StartsWith("Find", StringComparison.Ordinal));
        methods.ShouldAllBe(method =>
            !method.Name.Contains("Account", StringComparison.Ordinal) &&
            !method.Name.Contains("Session", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("certification-movie-list")]
    [InlineData("certifications-tv-list")]
    [InlineData("changes-movie-list")]
    [InlineData("changes-people-list")]
    [InlineData("changes-tv-list")]
    [InlineData("collection-details")]
    [InlineData("collection-images")]
    [InlineData("collection-translations")]
    [InlineData("company-details")]
    [InlineData("company-alternative-names")]
    [InlineData("company-images")]
    [InlineData("configuration-details")]
    [InlineData("configuration-countries")]
    [InlineData("configuration-jobs")]
    [InlineData("configuration-languages")]
    [InlineData("configuration-primary-translations")]
    [InlineData("configuration-timezones")]
    [InlineData("credit-details")]
    [InlineData("discover-movie")]
    [InlineData("discover-tv")]
    [InlineData("find-by-id")]
    [InlineData("genre-movie-list")]
    [InlineData("genre-tv-list")]
    [InlineData("keyword-details")]
    [InlineData("keyword-movies")]
    [InlineData("list-check-item-status")]
    [InlineData("list-details")]
    [InlineData("movie-now-playing-list")]
    [InlineData("movie-popular-list")]
    [InlineData("movie-top-rated-list")]
    [InlineData("movie-upcoming-list")]
    [InlineData("movie-details")]
    [InlineData("movie-alternative-titles")]
    [InlineData("movie-changes")]
    [InlineData("movie-credits")]
    [InlineData("movie-external-ids")]
    [InlineData("movie-images")]
    [InlineData("movie-keywords")]
    [InlineData("movie-latest-id")]
    [InlineData("movie-lists")]
    [InlineData("movie-recommendations")]
    [InlineData("movie-release-dates")]
    [InlineData("movie-reviews")]
    [InlineData("movie-similar")]
    [InlineData("movie-translations")]
    [InlineData("movie-videos")]
    [InlineData("movie-watch-providers")]
    [InlineData("network-details")]
    [InlineData("details-copy")]
    [InlineData("alternative-names-copy")]
    [InlineData("person-popular-list")]
    [InlineData("person-details")]
    [InlineData("person-changes")]
    [InlineData("person-combined-credits")]
    [InlineData("person-external-ids")]
    [InlineData("person-images")]
    [InlineData("person-latest-id")]
    [InlineData("person-movie-credits")]
    [InlineData("person-tv-credits")]
    [InlineData("person-tagged-images")]
    [InlineData("translations")]
    [InlineData("review-details")]
    [InlineData("search-collection")]
    [InlineData("search-company")]
    [InlineData("search-keyword")]
    [InlineData("search-movie")]
    [InlineData("search-multi")]
    [InlineData("search-person")]
    [InlineData("search-tv")]
    [InlineData("trending-all")]
    [InlineData("trending-movies")]
    [InlineData("trending-people")]
    [InlineData("trending-tv")]
    [InlineData("tv-series-airing-today-list")]
    [InlineData("tv-series-on-the-air-list")]
    [InlineData("tv-series-popular-list")]
    [InlineData("tv-series-top-rated-list")]
    [InlineData("tv-series-details")]
    [InlineData("tv-series-aggregate-credits")]
    [InlineData("tv-series-alternative-titles")]
    [InlineData("tv-series-changes")]
    [InlineData("tv-series-content-ratings")]
    [InlineData("tv-series-credits")]
    [InlineData("tv-series-episode-groups")]
    [InlineData("tv-series-external-ids")]
    [InlineData("tv-series-images")]
    [InlineData("tv-series-keywords")]
    [InlineData("tv-series-latest-id")]
    [InlineData("lists-copy")]
    [InlineData("tv-series-recommendations")]
    [InlineData("tv-series-reviews")]
    [InlineData("tv-series-screened-theatrically")]
    [InlineData("tv-series-similar")]
    [InlineData("tv-series-translations")]
    [InlineData("tv-series-videos")]
    [InlineData("tv-series-watch-providers")]
    [InlineData("tv-season-details")]
    [InlineData("tv-season-aggregate-credits")]
    [InlineData("tv-season-changes-by-id")]
    [InlineData("tv-season-credits")]
    [InlineData("tv-season-external-ids")]
    [InlineData("tv-season-images")]
    [InlineData("tv-season-translations")]
    [InlineData("tv-season-videos")]
    [InlineData("tv-season-watch-providers")]
    [InlineData("tv-episode-details")]
    [InlineData("tv-episode-changes-by-id")]
    [InlineData("tv-episode-credits")]
    [InlineData("tv-episode-external-ids")]
    [InlineData("tv-episode-images")]
    [InlineData("tv-episode-translations")]
    [InlineData("tv-episode-videos")]
    [InlineData("tv-episode-group-details")]
    [InlineData("watch-providers-available-regions")]
    [InlineData("watch-providers-movie-list")]
    [InlineData("watch-provider-tv-list")]
    public async Task DocumentedOperation_SendsContractRequestAndReadsResponse(string operation)
    {
        using var fixture = JsonDocument.Parse(await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Responses", "v3-contract.json"), Token));
        using var handler = new ContractHandler(fixture.RootElement.GetProperty(operation).GetRawText());
        using var http = new HttpClient(handler);
        var client = new TmdbClient(http, Options.Create(new TmdbOptions { AccessToken = "app-token", Language = "es-MX" }));
        JsonElement result;
        switch (operation)
        {
            case "certification-movie-list":
                result = JsonSerializer.SerializeToElement(await client.GetMovieCertificationsAsync(Token), TmdbJsonContext.Default.TmdbCertifications);
                handler.Uri.ShouldBe("/3/certification/movie/list");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "certifications-tv-list":
                result = JsonSerializer.SerializeToElement(await client.GetTvCertificationsAsync(Token), TmdbJsonContext.Default.TmdbCertifications);
                handler.Uri.ShouldBe("/3/certification/tv/list");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "changes-movie-list":
                result = JsonSerializer.SerializeToElement(await client.GetMovieChangeListAsync(new TmdbChangesQuery { EndDate = new DateOnly(2026, 12, 2), Page = 2, StartDate = new DateOnly(2026, 12, 1) }, Token), TmdbJsonContext.Default.TmdbPageTmdbChangedItem);
                handler.Uri.ShouldBe("/3/movie/changes?end_date=2026-12-02&page=2&start_date=2026-12-01");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "changes-people-list":
                result = JsonSerializer.SerializeToElement(await client.GetPersonChangeListAsync(new TmdbChangesQuery { EndDate = new DateOnly(2026, 12, 2), Page = 2, StartDate = new DateOnly(2026, 12, 1) }, Token), TmdbJsonContext.Default.TmdbPageTmdbChangedItem);
                handler.Uri.ShouldBe("/3/person/changes?end_date=2026-12-02&page=2&start_date=2026-12-01");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "changes-tv-list":
                result = JsonSerializer.SerializeToElement(await client.GetTvChangeListAsync(new TmdbChangesQuery { EndDate = new DateOnly(2026, 12, 2), Page = 2, StartDate = new DateOnly(2026, 12, 1) }, Token), TmdbJsonContext.Default.TmdbPageTmdbChangedItem);
                handler.Uri.ShouldBe("/3/tv/changes?end_date=2026-12-02&page=2&start_date=2026-12-01");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "collection-details":
                result = JsonSerializer.SerializeToElement(await client.GetCollectionAsync(42, new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbCollectionDetails);
                handler.Uri.ShouldBe("/3/collection/42?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "collection-images":
                result = JsonSerializer.SerializeToElement(await client.GetCollectionImagesAsync(42, new TmdbImagesQuery { IncludeImageLanguage = "en", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbImages);
                handler.Uri.ShouldBe("/3/collection/42/images?include_image_language=en&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "collection-translations":
                result = JsonSerializer.SerializeToElement(await client.GetCollectionTranslationsAsync(42, Token), TmdbJsonContext.Default.TmdbTranslations);
                handler.Uri.ShouldBe("/3/collection/42/translations");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "company-details":
                result = JsonSerializer.SerializeToElement(await client.GetCompanyAsync(42, Token), TmdbJsonContext.Default.TmdbCompany);
                handler.Uri.ShouldBe("/3/company/42");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "company-alternative-names":
                result = JsonSerializer.SerializeToElement(await client.GetCompanyAlternativeNamesAsync(42, Token), TmdbJsonContext.Default.TmdbCompanyAlternativeNamesResponse);
                handler.Uri.ShouldBe("/3/company/42/alternative_names");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "company-images":
                result = JsonSerializer.SerializeToElement(await client.GetCompanyImagesAsync(42, Token), TmdbJsonContext.Default.TmdbImages);
                handler.Uri.ShouldBe("/3/company/42/images");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "configuration-details":
                result = JsonSerializer.SerializeToElement(await client.GetConfigurationAsync(Token), TmdbJsonContext.Default.TmdbConfiguration);
                handler.Uri.ShouldBe("/3/configuration");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "configuration-countries":
                result = JsonSerializer.SerializeToElement(await client.GetCountriesAsync(new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.IReadOnlyListTmdbCountry);
                handler.Uri.ShouldBe("/3/configuration/countries?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "configuration-jobs":
                result = JsonSerializer.SerializeToElement(await client.GetJobsAsync(Token), TmdbJsonContext.Default.IReadOnlyListTmdbDepartment);
                handler.Uri.ShouldBe("/3/configuration/jobs");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "configuration-languages":
                result = JsonSerializer.SerializeToElement(await client.GetLanguagesAsync(Token), TmdbJsonContext.Default.IReadOnlyListTmdbLanguage);
                handler.Uri.ShouldBe("/3/configuration/languages");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "configuration-primary-translations":
                result = JsonSerializer.SerializeToElement(await client.GetPrimaryTranslationsAsync(Token), TmdbJsonContext.Default.IReadOnlyListstring);
                handler.Uri.ShouldBe("/3/configuration/primary_translations");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "configuration-timezones":
                result = JsonSerializer.SerializeToElement(await client.GetTimezonesAsync(Token), TmdbJsonContext.Default.IReadOnlyListTmdbTimezone);
                handler.Uri.ShouldBe("/3/configuration/timezones");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "credit-details":
                result = JsonSerializer.SerializeToElement(await client.GetCreditAsync("example-id", new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbCreditResponse);
                handler.Uri.ShouldBe("/3/credit/example-id?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "discover-movie":
                result = JsonSerializer.SerializeToElement(await client.DiscoverMoviesAsync(new TmdbDiscoverMoviesQuery { Certification = "Example", CertificationGte = "Example", CertificationLte = "Example", CertificationCountry = "US", IncludeAdult = true, IncludeVideo = true, Language = "en-US", Page = 2, PrimaryReleaseYear = 2026, PrimaryReleaseDateGte = new DateOnly(2026, 12, 1), PrimaryReleaseDateLte = new DateOnly(2026, 12, 2), Region = "US", ReleaseDateGte = new DateOnly(2026, 12, 1), ReleaseDateLte = new DateOnly(2026, 12, 2), SortBy = "original_title.asc", VoteAverageGte = 1, VoteAverageLte = 1, VoteCountGte = 1, VoteCountLte = 1, WatchRegion = "US", WithCast = "1|2", WithCompanies = "1|2", WithCrew = "1|2", WithGenres = "1|2", WithKeywords = "1|2", WithOriginCountry = "US", WithOriginalLanguage = "en", WithPeople = "1|2", WithReleaseType = "1", WithRuntimeGte = 1, WithRuntimeLte = 1, WithWatchMonetizationTypes = "1|2", WithWatchProviders = "1|2", WithoutCompanies = "1|2", WithoutGenres = "1|2", WithoutKeywords = "1|2", WithoutWatchProviders = "1|2", Year = 2026 }, Token), TmdbJsonContext.Default.TmdbPageTmdbMovieResult);
                handler.Uri.ShouldBe("/3/discover/movie?certification=Example&certification.gte=Example&certification.lte=Example&certification_country=US&include_adult=true&include_video=true&language=en-US&page=2&primary_release_date.gte=2026-12-01&primary_release_date.lte=2026-12-02&primary_release_year=2026&region=US&release_date.gte=2026-12-01&release_date.lte=2026-12-02&sort_by=original_title.asc&vote_average.gte=1&vote_average.lte=1&vote_count.gte=1&vote_count.lte=1&watch_region=US&with_cast=1%7C2&with_companies=1%7C2&with_crew=1%7C2&with_genres=1%7C2&with_keywords=1%7C2&with_origin_country=US&with_original_language=en&with_people=1%7C2&with_release_type=1&with_runtime.gte=1&with_runtime.lte=1&with_watch_monetization_types=1%7C2&with_watch_providers=1%7C2&without_companies=1%7C2&without_genres=1%7C2&without_keywords=1%7C2&without_watch_providers=1%7C2&year=2026");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "discover-tv":
                result = JsonSerializer.SerializeToElement(await client.DiscoverTvAsync(new TmdbDiscoverTvQuery { AirDateGte = new DateOnly(2026, 12, 1), AirDateLte = new DateOnly(2026, 12, 2), FirstAirDateYear = 2026, FirstAirDateGte = new DateOnly(2026, 12, 1), FirstAirDateLte = new DateOnly(2026, 12, 2), IncludeAdult = true, IncludeNullFirstAirDates = true, Language = "en-US", Page = 2, ScreenedTheatrically = true, SortBy = "first_air_date.asc", Timezone = "America/Costa_Rica", VoteAverageGte = 1, VoteAverageLte = 1, VoteCountGte = 1, VoteCountLte = 1, WatchRegion = "US", WithCompanies = "1|2", WithGenres = "1|2", WithKeywords = "1|2", WithNetworks = 1, WithOriginCountry = "US", WithOriginalLanguage = "en", WithRuntimeGte = 1, WithRuntimeLte = 1, WithStatus = "1|2", WithWatchMonetizationTypes = "1|2", WithWatchProviders = "1|2", WithoutCompanies = "1|2", WithoutGenres = "1|2", WithoutKeywords = "1|2", WithoutWatchProviders = "1|2", WithType = "1|2" }, Token), TmdbJsonContext.Default.TmdbPageTmdbTvResult);
                handler.Uri.ShouldBe("/3/discover/tv?air_date.gte=2026-12-01&air_date.lte=2026-12-02&first_air_date.gte=2026-12-01&first_air_date.lte=2026-12-02&first_air_date_year=2026&include_adult=true&include_null_first_air_dates=true&language=en-US&page=2&screened_theatrically=true&sort_by=first_air_date.asc&timezone=America%2FCosta_Rica&vote_average.gte=1&vote_average.lte=1&vote_count.gte=1&vote_count.lte=1&watch_region=US&with_companies=1%7C2&with_genres=1%7C2&with_keywords=1%7C2&with_networks=1&with_origin_country=US&with_original_language=en&with_runtime.gte=1&with_runtime.lte=1&with_status=1%7C2&with_type=1%7C2&with_watch_monetization_types=1%7C2&with_watch_providers=1%7C2&without_companies=1%7C2&without_genres=1%7C2&without_keywords=1%7C2&without_watch_providers=1%7C2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "find-by-id":
                result = JsonSerializer.SerializeToElement(await client.FindWithOptionsAsync("tt0000042", new TmdbFindQuery { ExternalSource = "imdb_id", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbFindResult);
                handler.Uri.ShouldBe("/3/find/tt0000042?external_source=imdb_id&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "genre-movie-list":
                result = JsonSerializer.SerializeToElement(await client.GetMovieGenresWithOptionsAsync(new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbMovieGenresResponse);
                handler.Uri.ShouldBe("/3/genre/movie/list?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "genre-tv-list":
                result = JsonSerializer.SerializeToElement(await client.GetTvGenresWithOptionsAsync(new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbTvGenresResponse);
                handler.Uri.ShouldBe("/3/genre/tv/list?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "keyword-details":
                result = JsonSerializer.SerializeToElement(await client.GetKeywordAsync(42, Token), TmdbJsonContext.Default.TmdbKeyword);
                handler.Uri.ShouldBe("/3/keyword/42");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "keyword-movies":
                result = JsonSerializer.SerializeToElement(await client.GetKeywordMoviesAsync("example-id", new TmdbKeywordMoviesQuery { IncludeAdult = true, Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbMovieResult);
                handler.Uri.ShouldBe("/3/keyword/example-id/movies?include_adult=true&language=en-US&page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "list-check-item-status":
                result = JsonSerializer.SerializeToElement(await client.GetListItemStatusAsync(42, new TmdbListItemStatusQuery { Language = "en-US", MovieId = 1 }, Token), TmdbJsonContext.Default.TmdbListItemStatusResponse);
                handler.Uri.ShouldBe("/3/list/42/item_status?language=en-US&movie_id=1");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "list-details":
                result = JsonSerializer.SerializeToElement(await client.GetListAsync(42, new TmdbPageQuery { Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbListResponse);
                handler.Uri.ShouldBe("/3/list/42?language=en-US&page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-now-playing-list":
                result = JsonSerializer.SerializeToElement(await client.GetNowPlayingMoviesAsync(new TmdbRegionalPageQuery { Language = "en-US", Page = 2, Region = "US" }, Token), TmdbJsonContext.Default.TmdbPageTmdbMovieResult);
                handler.Uri.ShouldBe("/3/movie/now_playing?language=en-US&page=2&region=US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-popular-list":
                result = JsonSerializer.SerializeToElement(await client.GetPopularMoviesAsync(new TmdbRegionalPageQuery { Language = "en-US", Page = 2, Region = "US" }, Token), TmdbJsonContext.Default.TmdbPageTmdbMovieResult);
                handler.Uri.ShouldBe("/3/movie/popular?language=en-US&page=2&region=US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-top-rated-list":
                result = JsonSerializer.SerializeToElement(await client.GetTopRatedMoviesAsync(new TmdbRegionalPageQuery { Language = "en-US", Page = 2, Region = "US" }, Token), TmdbJsonContext.Default.TmdbPageTmdbMovieResult);
                handler.Uri.ShouldBe("/3/movie/top_rated?language=en-US&page=2&region=US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-upcoming-list":
                result = JsonSerializer.SerializeToElement(await client.GetUpcomingMoviesAsync(new TmdbRegionalPageQuery { Language = "en-US", Page = 2, Region = "US" }, Token), TmdbJsonContext.Default.TmdbPageTmdbMovieResult);
                handler.Uri.ShouldBe("/3/movie/upcoming?language=en-US&page=2&region=US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-details":
                result = JsonSerializer.SerializeToElement(await client.GetMovieWithOptionsAsync(42, new TmdbDetailsQuery { AppendToResponse = "videos,images", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbMovie);
                handler.Uri.ShouldBe("/3/movie/42?append_to_response=videos%2Cimages&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-alternative-titles":
                result = JsonSerializer.SerializeToElement(await client.GetMovieAlternativeTitlesWithOptionsAsync(42, new TmdbAlternativeTitlesQuery { Country = "US" }, Token), TmdbJsonContext.Default.TmdbAlternativeTitles);
                handler.Uri.ShouldBe("/3/movie/42/alternative_titles?country=US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-changes":
                result = JsonSerializer.SerializeToElement(await client.GetMovieChangesAsync(42, new TmdbChangesQuery { EndDate = new DateOnly(2026, 12, 2), Page = 2, StartDate = new DateOnly(2026, 12, 1) }, Token), TmdbJsonContext.Default.TmdbChanges);
                handler.Uri.ShouldBe("/3/movie/42/changes?end_date=2026-12-02&page=2&start_date=2026-12-01");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-credits":
                result = JsonSerializer.SerializeToElement(await client.GetMovieCreditsWithOptionsAsync(42, new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbCredits);
                handler.Uri.ShouldBe("/3/movie/42/credits?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-external-ids":
                result = JsonSerializer.SerializeToElement(await client.GetMovieExternalIdsAsync(42, Token), TmdbJsonContext.Default.TmdbExternalIds);
                handler.Uri.ShouldBe("/3/movie/42/external_ids");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-images":
                result = JsonSerializer.SerializeToElement(await client.GetMovieImagesWithOptionsAsync(42, new TmdbImagesQuery { IncludeImageLanguage = "en", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbImages);
                handler.Uri.ShouldBe("/3/movie/42/images?include_image_language=en&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-keywords":
                result = JsonSerializer.SerializeToElement(await client.GetMovieKeywordsAsync("example-id", Token), TmdbJsonContext.Default.TmdbKeywords);
                handler.Uri.ShouldBe("/3/movie/example-id/keywords");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-latest-id":
                result = JsonSerializer.SerializeToElement(await client.GetLatestMovieAsync(Token), TmdbJsonContext.Default.TmdbMovie);
                handler.Uri.ShouldBe("/3/movie/latest");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-lists":
                result = JsonSerializer.SerializeToElement(await client.GetMovieListsAsync(42, new TmdbPageQuery { Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbListSummary);
                handler.Uri.ShouldBe("/3/movie/42/lists?language=en-US&page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-recommendations":
                result = JsonSerializer.SerializeToElement(await client.GetMovieRecommendationsAsync(42, new TmdbPageQuery { Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbMovieResult);
                handler.Uri.ShouldBe("/3/movie/42/recommendations?language=en-US&page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-release-dates":
                result = JsonSerializer.SerializeToElement(await client.GetMovieReleaseDatesAsync(42, Token), TmdbJsonContext.Default.TmdbReleaseDates);
                handler.Uri.ShouldBe("/3/movie/42/release_dates");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-reviews":
                result = JsonSerializer.SerializeToElement(await client.GetMovieReviewsAsync(42, new TmdbPageQuery { Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbReview);
                handler.Uri.ShouldBe("/3/movie/42/reviews?language=en-US&page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-similar":
                result = JsonSerializer.SerializeToElement(await client.GetSimilarMoviesAsync(42, new TmdbPageQuery { Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbMovieResult);
                handler.Uri.ShouldBe("/3/movie/42/similar?language=en-US&page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-translations":
                result = JsonSerializer.SerializeToElement(await client.GetMovieTranslationsAsync(42, Token), TmdbJsonContext.Default.TmdbTranslations);
                handler.Uri.ShouldBe("/3/movie/42/translations");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-videos":
                result = JsonSerializer.SerializeToElement(await client.GetMovieVideosAsync(42, new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbVideos);
                handler.Uri.ShouldBe("/3/movie/42/videos?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "movie-watch-providers":
                result = JsonSerializer.SerializeToElement(await client.GetMovieWatchProvidersAsync(42, Token), TmdbJsonContext.Default.TmdbWatchProviders);
                handler.Uri.ShouldBe("/3/movie/42/watch/providers");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "network-details":
                result = JsonSerializer.SerializeToElement(await client.GetNetworkAsync(42, Token), TmdbJsonContext.Default.TmdbNetwork);
                handler.Uri.ShouldBe("/3/network/42");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "details-copy":
                result = JsonSerializer.SerializeToElement(await client.GetNetworkAlternativeNamesAsync(42, Token), TmdbJsonContext.Default.TmdbNetworkAlternativeNamesResponse);
                handler.Uri.ShouldBe("/3/network/42/alternative_names");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "alternative-names-copy":
                result = JsonSerializer.SerializeToElement(await client.GetNetworkImagesAsync(42, Token), TmdbJsonContext.Default.TmdbImages);
                handler.Uri.ShouldBe("/3/network/42/images");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "person-popular-list":
                result = JsonSerializer.SerializeToElement(await client.GetPopularPeopleAsync(new TmdbPageQuery { Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbPersonResult);
                handler.Uri.ShouldBe("/3/person/popular?language=en-US&page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "person-details":
                result = JsonSerializer.SerializeToElement(await client.GetPersonAsync(42, new TmdbDetailsQuery { AppendToResponse = "videos,images", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbPerson);
                handler.Uri.ShouldBe("/3/person/42?append_to_response=videos%2Cimages&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "person-changes":
                result = JsonSerializer.SerializeToElement(await client.GetPersonChangesAsync(42, new TmdbChangesQuery { EndDate = new DateOnly(2026, 12, 2), Page = 2, StartDate = new DateOnly(2026, 12, 1) }, Token), TmdbJsonContext.Default.TmdbChanges);
                handler.Uri.ShouldBe("/3/person/42/changes?end_date=2026-12-02&page=2&start_date=2026-12-01");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "person-combined-credits":
                result = JsonSerializer.SerializeToElement(await client.GetPersonCombinedCreditsAsync("example-id", new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbPersonCredits);
                handler.Uri.ShouldBe("/3/person/example-id/combined_credits?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "person-external-ids":
                result = JsonSerializer.SerializeToElement(await client.GetPersonExternalIdsAsync(42, Token), TmdbJsonContext.Default.TmdbExternalIds);
                handler.Uri.ShouldBe("/3/person/42/external_ids");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "person-images":
                result = JsonSerializer.SerializeToElement(await client.GetPersonImagesAsync(42, Token), TmdbJsonContext.Default.TmdbImages);
                handler.Uri.ShouldBe("/3/person/42/images");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "person-latest-id":
                result = JsonSerializer.SerializeToElement(await client.GetLatestPersonAsync(Token), TmdbJsonContext.Default.TmdbPerson);
                handler.Uri.ShouldBe("/3/person/latest");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "person-movie-credits":
                result = JsonSerializer.SerializeToElement(await client.GetPersonMovieCreditsAsync(42, new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbPersonCredits);
                handler.Uri.ShouldBe("/3/person/42/movie_credits?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "person-tv-credits":
                result = JsonSerializer.SerializeToElement(await client.GetPersonTvCreditsAsync(42, new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbPersonCredits);
                handler.Uri.ShouldBe("/3/person/42/tv_credits?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "person-tagged-images":
                result = JsonSerializer.SerializeToElement(await client.GetPersonTaggedImagesAsync(42, new TmdbPaginationQuery { Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbTaggedImage);
                handler.Uri.ShouldBe("/3/person/42/tagged_images?page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "translations":
                result = JsonSerializer.SerializeToElement(await client.GetPersonTranslationsAsync(42, Token), TmdbJsonContext.Default.TmdbTranslations);
                handler.Uri.ShouldBe("/3/person/42/translations");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "review-details":
                result = JsonSerializer.SerializeToElement(await client.GetReviewAsync("example-id", Token), TmdbJsonContext.Default.TmdbReview);
                handler.Uri.ShouldBe("/3/review/example-id");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "search-collection":
                result = JsonSerializer.SerializeToElement(await client.SearchCollectionsAsync(new TmdbCollectionsQuery { Query = "Example & Title", IncludeAdult = true, Language = "en-US", Page = 2, Region = "US" }, Token), TmdbJsonContext.Default.TmdbPageTmdbCollectionSummary);
                handler.Uri.ShouldBe("/3/search/collection?include_adult=true&language=en-US&page=2&query=Example%20%26%20Title&region=US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "search-company":
                result = JsonSerializer.SerializeToElement(await client.SearchCompaniesAsync(new TmdbCompaniesQuery { Query = "Example & Title", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbCompanySummary);
                handler.Uri.ShouldBe("/3/search/company?page=2&query=Example%20%26%20Title");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "search-keyword":
                result = JsonSerializer.SerializeToElement(await client.SearchKeywordsAsync(new TmdbCompaniesQuery { Query = "Example & Title", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbKeyword);
                handler.Uri.ShouldBe("/3/search/keyword?page=2&query=Example%20%26%20Title");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "search-movie":
                result = JsonSerializer.SerializeToElement(await client.SearchMoviesWithOptionsAsync(new TmdbMovieSearchQuery { Query = "Example & Title", IncludeAdult = true, Language = "en-US", PrimaryReleaseYear = "Example", Page = 2, Region = "US", Year = "Example" }, Token), TmdbJsonContext.Default.TmdbPageTmdbMovieResult);
                handler.Uri.ShouldBe("/3/search/movie?include_adult=true&language=en-US&page=2&primary_release_year=Example&query=Example%20%26%20Title&region=US&year=Example");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "search-multi":
                result = JsonSerializer.SerializeToElement(await client.SearchMultiAsync(new TmdbMultiQuery { Query = "Example & Title", IncludeAdult = true, Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbMediaResult);
                handler.Uri.ShouldBe("/3/search/multi?include_adult=true&language=en-US&page=2&query=Example%20%26%20Title");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "search-person":
                result = JsonSerializer.SerializeToElement(await client.SearchPeopleAsync(new TmdbMultiQuery { Query = "Example & Title", IncludeAdult = true, Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbPersonResult);
                handler.Uri.ShouldBe("/3/search/person?include_adult=true&language=en-US&page=2&query=Example%20%26%20Title");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "search-tv":
                result = JsonSerializer.SerializeToElement(await client.SearchTvWithOptionsAsync(new TmdbTvSearchQuery { Query = "Example & Title", FirstAirDateYear = 2026, IncludeAdult = true, Language = "en-US", Page = 2, Year = 2026 }, Token), TmdbJsonContext.Default.TmdbPageTmdbTvResult);
                handler.Uri.ShouldBe("/3/search/tv?first_air_date_year=2026&include_adult=true&language=en-US&page=2&query=Example%20%26%20Title&year=2026");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "trending-all":
                result = JsonSerializer.SerializeToElement(await client.GetTrendingAllAsync("day", new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbPageTmdbMediaResult);
                handler.Uri.ShouldBe("/3/trending/all/day?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "trending-movies":
                result = JsonSerializer.SerializeToElement(await client.GetTrendingMoviesAsync("day", new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbPageTmdbMovieResult);
                handler.Uri.ShouldBe("/3/trending/movie/day?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "trending-people":
                result = JsonSerializer.SerializeToElement(await client.GetTrendingPeopleAsync("day", new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbPageTmdbPersonResult);
                handler.Uri.ShouldBe("/3/trending/person/day?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "trending-tv":
                result = JsonSerializer.SerializeToElement(await client.GetTrendingTvAsync("day", new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbPageTmdbTvResult);
                handler.Uri.ShouldBe("/3/trending/tv/day?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-airing-today-list":
                result = JsonSerializer.SerializeToElement(await client.GetAiringTodayTvAsync(new TmdbAiringTodayTvQuery { Language = "en-US", Page = 2, Timezone = "America/Costa_Rica" }, Token), TmdbJsonContext.Default.TmdbPageTmdbTvResult);
                handler.Uri.ShouldBe("/3/tv/airing_today?language=en-US&page=2&timezone=America%2FCosta_Rica");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-on-the-air-list":
                result = JsonSerializer.SerializeToElement(await client.GetOnTheAirTvAsync(new TmdbAiringTodayTvQuery { Language = "en-US", Page = 2, Timezone = "America/Costa_Rica" }, Token), TmdbJsonContext.Default.TmdbPageTmdbTvResult);
                handler.Uri.ShouldBe("/3/tv/on_the_air?language=en-US&page=2&timezone=America%2FCosta_Rica");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-popular-list":
                result = JsonSerializer.SerializeToElement(await client.GetPopularTvAsync(new TmdbPageQuery { Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbTvResult);
                handler.Uri.ShouldBe("/3/tv/popular?language=en-US&page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-top-rated-list":
                result = JsonSerializer.SerializeToElement(await client.GetTopRatedTvAsync(new TmdbPageQuery { Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbTvResult);
                handler.Uri.ShouldBe("/3/tv/top_rated?language=en-US&page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-details":
                result = JsonSerializer.SerializeToElement(await client.GetTvWithOptionsAsync(42, new TmdbDetailsQuery { AppendToResponse = "videos,images", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbTv);
                handler.Uri.ShouldBe("/3/tv/42?append_to_response=videos%2Cimages&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-aggregate-credits":
                result = JsonSerializer.SerializeToElement(await client.GetTvAggregateCreditsAsync(42, new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbAggregateCredits);
                handler.Uri.ShouldBe("/3/tv/42/aggregate_credits?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-alternative-titles":
                result = JsonSerializer.SerializeToElement(await client.GetTvAlternativeTitlesAsync(42, Token), TmdbJsonContext.Default.TmdbAlternativeTitles);
                handler.Uri.ShouldBe("/3/tv/42/alternative_titles");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-changes":
                result = JsonSerializer.SerializeToElement(await client.GetTvChangesAsync(42, new TmdbChangesQuery { EndDate = new DateOnly(2026, 12, 2), Page = 2, StartDate = new DateOnly(2026, 12, 1) }, Token), TmdbJsonContext.Default.TmdbChanges);
                handler.Uri.ShouldBe("/3/tv/42/changes?end_date=2026-12-02&page=2&start_date=2026-12-01");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-content-ratings":
                result = JsonSerializer.SerializeToElement(await client.GetTvContentRatingsAsync(42, Token), TmdbJsonContext.Default.TmdbContentRatings);
                handler.Uri.ShouldBe("/3/tv/42/content_ratings");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-credits":
                result = JsonSerializer.SerializeToElement(await client.GetTvCreditsWithOptionsAsync(42, new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbCredits);
                handler.Uri.ShouldBe("/3/tv/42/credits?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-episode-groups":
                result = JsonSerializer.SerializeToElement(await client.GetTvEpisodeGroupsAsync(42, Token), TmdbJsonContext.Default.TmdbTvEpisodeGroupsResponse);
                handler.Uri.ShouldBe("/3/tv/42/episode_groups");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-external-ids":
                result = JsonSerializer.SerializeToElement(await client.GetTvExternalIdsAsync(42, Token), TmdbJsonContext.Default.TmdbExternalIds);
                handler.Uri.ShouldBe("/3/tv/42/external_ids");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-images":
                result = JsonSerializer.SerializeToElement(await client.GetTvImagesWithOptionsAsync(42, new TmdbImagesQuery { IncludeImageLanguage = "en", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbImages);
                handler.Uri.ShouldBe("/3/tv/42/images?include_image_language=en&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-keywords":
                result = JsonSerializer.SerializeToElement(await client.GetTvKeywordsAsync(42, Token), TmdbJsonContext.Default.TmdbKeywords);
                handler.Uri.ShouldBe("/3/tv/42/keywords");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-latest-id":
                result = JsonSerializer.SerializeToElement(await client.GetLatestTvAsync(Token), TmdbJsonContext.Default.TmdbTv);
                handler.Uri.ShouldBe("/3/tv/latest");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "lists-copy":
                result = JsonSerializer.SerializeToElement(await client.GetTvListsAsync(42, new TmdbPageQuery { Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbListSummary);
                handler.Uri.ShouldBe("/3/tv/42/lists?language=en-US&page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-recommendations":
                result = JsonSerializer.SerializeToElement(await client.GetTvRecommendationsAsync(42, new TmdbPageQuery { Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbTvResult);
                handler.Uri.ShouldBe("/3/tv/42/recommendations?language=en-US&page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-reviews":
                result = JsonSerializer.SerializeToElement(await client.GetTvReviewsAsync(42, new TmdbPageQuery { Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbReview);
                handler.Uri.ShouldBe("/3/tv/42/reviews?language=en-US&page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-screened-theatrically":
                result = JsonSerializer.SerializeToElement(await client.GetTvTheatricalScreeningsAsync(42, Token), TmdbJsonContext.Default.TmdbTvTheatricalScreeningsResponse);
                handler.Uri.ShouldBe("/3/tv/42/screened_theatrically");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-similar":
                result = JsonSerializer.SerializeToElement(await client.GetSimilarTvAsync("example-id", new TmdbPageQuery { Language = "en-US", Page = 2 }, Token), TmdbJsonContext.Default.TmdbPageTmdbTvResult);
                handler.Uri.ShouldBe("/3/tv/example-id/similar?language=en-US&page=2");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-translations":
                result = JsonSerializer.SerializeToElement(await client.GetTvTranslationsAsync(42, Token), TmdbJsonContext.Default.TmdbTranslations);
                handler.Uri.ShouldBe("/3/tv/42/translations");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-videos":
                result = JsonSerializer.SerializeToElement(await client.GetTvVideosAsync(42, new TmdbTvVideosQuery { IncludeVideoLanguage = "en", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbVideos);
                handler.Uri.ShouldBe("/3/tv/42/videos?include_video_language=en&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-series-watch-providers":
                result = JsonSerializer.SerializeToElement(await client.GetTvWatchProvidersAsync(42, Token), TmdbJsonContext.Default.TmdbWatchProviders);
                handler.Uri.ShouldBe("/3/tv/42/watch/providers");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-season-details":
                result = JsonSerializer.SerializeToElement(await client.GetSeasonWithOptionsAsync(42, 42, new TmdbDetailsQuery { AppendToResponse = "videos,images", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbSeason);
                handler.Uri.ShouldBe("/3/tv/42/season/42?append_to_response=videos%2Cimages&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-season-aggregate-credits":
                result = JsonSerializer.SerializeToElement(await client.GetSeasonAggregateCreditsAsync(42, 42, new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbAggregateCredits);
                handler.Uri.ShouldBe("/3/tv/42/season/42/aggregate_credits?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-season-changes-by-id":
                result = JsonSerializer.SerializeToElement(await client.GetSeasonChangesAsync(42, new TmdbChangesQuery { EndDate = new DateOnly(2026, 12, 2), Page = 2, StartDate = new DateOnly(2026, 12, 1) }, Token), TmdbJsonContext.Default.TmdbChanges);
                handler.Uri.ShouldBe("/3/tv/season/42/changes?end_date=2026-12-02&page=2&start_date=2026-12-01");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-season-credits":
                result = JsonSerializer.SerializeToElement(await client.GetSeasonCreditsAsync(42, 42, new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbCredits);
                handler.Uri.ShouldBe("/3/tv/42/season/42/credits?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-season-external-ids":
                result = JsonSerializer.SerializeToElement(await client.GetSeasonExternalIdsAsync(42, 42, Token), TmdbJsonContext.Default.TmdbExternalIds);
                handler.Uri.ShouldBe("/3/tv/42/season/42/external_ids");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-season-images":
                result = JsonSerializer.SerializeToElement(await client.GetSeasonImagesAsync(42, 42, new TmdbImagesQuery { IncludeImageLanguage = "en", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbImages);
                handler.Uri.ShouldBe("/3/tv/42/season/42/images?include_image_language=en&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-season-translations":
                result = JsonSerializer.SerializeToElement(await client.GetSeasonTranslationsAsync(42, 42, Token), TmdbJsonContext.Default.TmdbTranslations);
                handler.Uri.ShouldBe("/3/tv/42/season/42/translations");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-season-videos":
                result = JsonSerializer.SerializeToElement(await client.GetSeasonVideosAsync(42, 42, new TmdbTvVideosQuery { IncludeVideoLanguage = "en", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbVideos);
                handler.Uri.ShouldBe("/3/tv/42/season/42/videos?include_video_language=en&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-season-watch-providers":
                result = JsonSerializer.SerializeToElement(await client.GetSeasonWatchProvidersAsync(42, 42, new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbWatchProviders);
                handler.Uri.ShouldBe("/3/tv/42/season/42/watch/providers?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-episode-details":
                result = JsonSerializer.SerializeToElement(await client.GetEpisodeWithOptionsAsync(42, 42, 42, new TmdbDetailsQuery { AppendToResponse = "videos,images", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbEpisode);
                handler.Uri.ShouldBe("/3/tv/42/season/42/episode/42?append_to_response=videos%2Cimages&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-episode-changes-by-id":
                result = JsonSerializer.SerializeToElement(await client.GetEpisodeChangesAsync(42, Token), TmdbJsonContext.Default.TmdbChanges);
                handler.Uri.ShouldBe("/3/tv/episode/42/changes");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-episode-credits":
                result = JsonSerializer.SerializeToElement(await client.GetEpisodeCreditsAsync(42, 42, 42, new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbCredits);
                handler.Uri.ShouldBe("/3/tv/42/season/42/episode/42/credits?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-episode-external-ids":
                result = JsonSerializer.SerializeToElement(await client.GetEpisodeExternalIdsAsync(42, 42, "example-id", Token), TmdbJsonContext.Default.TmdbExternalIds);
                handler.Uri.ShouldBe("/3/tv/42/season/42/episode/example-id/external_ids");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-episode-images":
                result = JsonSerializer.SerializeToElement(await client.GetEpisodeImagesAsync(42, 42, 42, new TmdbImagesQuery { IncludeImageLanguage = "en", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbImages);
                handler.Uri.ShouldBe("/3/tv/42/season/42/episode/42/images?include_image_language=en&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-episode-translations":
                result = JsonSerializer.SerializeToElement(await client.GetEpisodeTranslationsAsync(42, 42, 42, Token), TmdbJsonContext.Default.TmdbTranslations);
                handler.Uri.ShouldBe("/3/tv/42/season/42/episode/42/translations");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-episode-videos":
                result = JsonSerializer.SerializeToElement(await client.GetEpisodeVideosAsync(42, 42, 42, new TmdbTvVideosQuery { IncludeVideoLanguage = "en", Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbVideos);
                handler.Uri.ShouldBe("/3/tv/42/season/42/episode/42/videos?include_video_language=en&language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "tv-episode-group-details":
                result = JsonSerializer.SerializeToElement(await client.GetEpisodeGroupAsync("example-id", Token), TmdbJsonContext.Default.TmdbEpisodeGroupResponse);
                handler.Uri.ShouldBe("/3/tv/episode_group/example-id");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "watch-providers-available-regions":
                result = JsonSerializer.SerializeToElement(await client.GetWatchRegionsAsync(new TmdbLanguageQuery { Language = "en-US" }, Token), TmdbJsonContext.Default.TmdbRegions);
                handler.Uri.ShouldBe("/3/watch/providers/regions?language=en-US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "watch-providers-movie-list":
                result = JsonSerializer.SerializeToElement(await client.GetMovieWatchProviderListAsync(new TmdbMovieWatchProviderListQuery { Language = "en-US", WatchRegion = "US" }, Token), TmdbJsonContext.Default.TmdbProviderCatalog);
                handler.Uri.ShouldBe("/3/watch/providers/movie?language=en-US&watch_region=US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            case "watch-provider-tv-list":
                result = JsonSerializer.SerializeToElement(await client.GetTvWatchProviderListAsync(new TmdbMovieWatchProviderListQuery { Language = "en-US", WatchRegion = "US" }, Token), TmdbJsonContext.Default.TmdbProviderCatalog);
                handler.Uri.ShouldBe("/3/watch/providers/tv?language=en-US&watch_region=US");
                handler.Method.ShouldBe("GET");
                handler.Body.ShouldBeNull();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(operation));
        }

        result.ValueKind.ShouldNotBe(JsonValueKind.Null);
        AssertFieldsPreserved(fixture.RootElement.GetProperty(operation), result);
        handler.Calls.ShouldBe(1);
        handler.Authorization.ShouldBe("Bearer app-token");
        handler.Accept.ShouldBe("application/json");
    }

    private static void AssertFieldsPreserved(JsonElement expected, JsonElement actual)
    {
        if (expected.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in expected.EnumerateObject())
            {
                // The established alternative-titles DTO unifies movie "titles" and TV "results".
                var name = property.Name == "results" && !actual.TryGetProperty("results", out _) && actual.TryGetProperty("titles", out _)
                    ? "titles" : property.Name;
                actual.TryGetProperty(name, out var value).ShouldBeTrue($"Missing response field {name}");
                AssertFieldsPreserved(property.Value, value);
            }
        }
        else if (expected.ValueKind == JsonValueKind.Array)
        {
            actual.GetArrayLength().ShouldBe(expected.GetArrayLength());
            for (var i = 0; i < expected.GetArrayLength(); i++)
            {
                AssertFieldsPreserved(expected[i], actual[i]);
            }
        }
        else if (expected.ValueKind == JsonValueKind.String && actual.ValueKind == JsonValueKind.String &&
                 expected.TryGetDateTimeOffset(out var expectedDate) && actual.TryGetDateTimeOffset(out var actualDate))
        {
            actualDate.ShouldBe(expectedDate);
        }
        else
        {
            JsonElement.DeepEquals(expected, actual).ShouldBeTrue($"Expected {expected.GetRawText()}, actual {actual.GetRawText()}");
        }
    }

    private sealed class ContractHandler(string response) : HttpMessageHandler
    {
        internal string? Uri { get; private set; }
        internal string? Method { get; private set; }
        internal string? Body { get; private set; }
        internal string? Authorization { get; private set; }
        internal string? Accept { get; private set; }
        internal int Calls { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Method.ShouldBe(HttpMethod.Get);
            request.Content.ShouldBeNull();
            request.Method.ShouldBe(HttpMethod.Get);
            request.Content.ShouldBeNull();
            Calls++;
            Uri = request.RequestUri!.AbsolutePath + request.RequestUri.Query;
            Method = request.Method.Method;
            Authorization = request.Headers.Authorization?.ToString();
            Accept = string.Join(",", request.Headers.Accept);
            Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(response) };
        }
    }
}
