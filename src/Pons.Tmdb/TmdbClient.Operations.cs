namespace Pons.Tmdb;

public sealed partial class TmdbClient
{
    /// <inheritdoc />
    public Task<TmdbCertifications> GetMovieCertificationsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieCertificationsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieCertificationsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbCertifications> GetTvCertificationsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvCertificationsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvCertificationsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbCollectionDetails> GetCollectionAsync(int collectionId, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCollectionAsync),
            (Client: this, collectionId: collectionId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCollectionAsync(args.collectionId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbImages> GetCollectionImagesAsync(int collectionId, TmdbImagesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCollectionImagesAsync),
            (Client: this, collectionId: collectionId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCollectionImagesAsync(args.collectionId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbTranslations> GetCollectionTranslationsAsync(int collectionId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCollectionTranslationsAsync),
            (Client: this, collectionId: collectionId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCollectionTranslationsAsync(args.collectionId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbCompany> GetCompanyAsync(int companyId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCompanyAsync),
            (Client: this, companyId: companyId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCompanyAsync(args.companyId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbCompanyAlternativeNamesResponse> GetCompanyAlternativeNamesAsync(int companyId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCompanyAlternativeNamesAsync),
            (Client: this, companyId: companyId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCompanyAlternativeNamesAsync(args.companyId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbImages> GetCompanyImagesAsync(int companyId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCompanyImagesAsync),
            (Client: this, companyId: companyId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCompanyImagesAsync(args.companyId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<TmdbCountry>> GetCountriesAsync(TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCountriesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCountriesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<TmdbDepartment>> GetJobsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetJobsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetJobsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<TmdbLanguage>> GetLanguagesAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetLanguagesAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetLanguagesAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetPrimaryTranslationsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPrimaryTranslationsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPrimaryTranslationsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<TmdbTimezone>> GetTimezonesAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTimezonesAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTimezonesAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbCreditResponse> GetCreditAsync(string creditId, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCreditAsync),
            (Client: this, creditId: creditId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCreditAsync(args.creditId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbMovieGenresResponse> GetMovieGenresWithOptionsAsync(TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieGenresWithOptionsAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieGenresWithOptionsAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbTvGenresResponse> GetTvGenresWithOptionsAsync(TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvGenresWithOptionsAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvGenresWithOptionsAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbKeyword> GetKeywordAsync(int keywordId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetKeywordAsync),
            (Client: this, keywordId: keywordId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetKeywordAsync(args.keywordId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbMovieResult>> GetKeywordMoviesAsync(string keywordId, TmdbKeywordMoviesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetKeywordMoviesAsync),
            (Client: this, keywordId: keywordId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetKeywordMoviesAsync(args.keywordId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbNetwork> GetNetworkAsync(int networkId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetNetworkAsync),
            (Client: this, networkId: networkId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetNetworkAsync(args.networkId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbNetworkAlternativeNamesResponse> GetNetworkAlternativeNamesAsync(int networkId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetNetworkAlternativeNamesAsync),
            (Client: this, networkId: networkId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetNetworkAlternativeNamesAsync(args.networkId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbImages> GetNetworkImagesAsync(int networkId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetNetworkImagesAsync),
            (Client: this, networkId: networkId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetNetworkImagesAsync(args.networkId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbReview> GetReviewAsync(string reviewId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetReviewAsync),
            (Client: this, reviewId: reviewId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetReviewAsync(args.reviewId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbRegions> GetWatchRegionsAsync(TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetWatchRegionsAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetWatchRegionsAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbProviderCatalog> GetMovieWatchProviderListAsync(TmdbMovieWatchProviderListQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieWatchProviderListAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieWatchProviderListAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbProviderCatalog> GetTvWatchProviderListAsync(TmdbMovieWatchProviderListQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvWatchProviderListAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvWatchProviderListAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbMovieResult>> SearchMoviesAsync(string query, int? year = null, int page = 1,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchMoviesAsync),
            (Client: this, query: query, year: year, page: page, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchMoviesAsync(args.query, args.year, args.page, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbTvResult>> SearchTvAsync(string query, int? firstAirYear = null, int page = 1,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchTvAsync),
            (Client: this, query: query, firstAirYear: firstAirYear, page: page, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchTvAsync(args.query, args.firstAirYear, args.page, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbFindResult> FindAsync(string externalId, string externalSource,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(FindAsync),
            (Client: this, externalId: externalId, externalSource: externalSource, cancellationToken: cancellationToken),
            static args => args.Client.CoreFindAsync(args.externalId, args.externalSource, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbMovie?> GetMovieAsync(int id,
        CancellationToken cancellationToken) =>
        _diagnostics.RunAsync(nameof(GetMovieAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbMovie?> GetMovieAsync(int id, TmdbMovieExtras extras = TmdbMovieExtras.None,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieAsync),
            (Client: this, id: id, extras: extras, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieAsync(args.id, args.extras, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbTv?> GetTvAsync(int id,
        CancellationToken cancellationToken) =>
        _diagnostics.RunAsync(nameof(GetTvAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbTv?> GetTvAsync(int id, TmdbTvExtras extras = TmdbTvExtras.None,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvAsync),
            (Client: this, id: id, extras: extras, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvAsync(args.id, args.extras, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbCredits?> GetMovieCreditsAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieCreditsAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieCreditsAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbCredits?> GetTvCreditsAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvCreditsAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvCreditsAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbExternalIds?> GetMovieExternalIdsAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieExternalIdsAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieExternalIdsAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbExternalIds?> GetTvExternalIdsAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvExternalIdsAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvExternalIdsAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbAlternativeTitles?> GetMovieAlternativeTitlesAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieAlternativeTitlesAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieAlternativeTitlesAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbAlternativeTitles?> GetTvAlternativeTitlesAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvAlternativeTitlesAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvAlternativeTitlesAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbTranslations?> GetMovieTranslationsAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieTranslationsAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieTranslationsAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbTranslations?> GetTvTranslationsAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvTranslationsAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvTranslationsAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbReleaseDates?> GetMovieReleaseDatesAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieReleaseDatesAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieReleaseDatesAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbContentRatings?> GetTvContentRatingsAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvContentRatingsAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvContentRatingsAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbEpisode?> GetEpisodeAsync(int seriesId, int season, int episode,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeAsync),
            (Client: this, seriesId: seriesId, season: season, episode: episode, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeAsync(args.seriesId, args.season, args.episode, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbSeason?> GetSeasonAsync(int seriesId, int season,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeasonAsync),
            (Client: this, seriesId: seriesId, season: season, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeasonAsync(args.seriesId, args.season, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbImages?> GetMovieImagesAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieImagesAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieImagesAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbImages?> GetTvImagesAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvImagesAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvImagesAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<TmdbGenre>> GetMovieGenresAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieGenresAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieGenresAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<TmdbGenre>> GetTvGenresAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvGenresAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvGenresAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbConfiguration> GetConfigurationAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetConfigurationAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetConfigurationAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbMovieResult>> DiscoverMoviesAsync(TmdbDiscoverMoviesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(DiscoverMoviesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreDiscoverMoviesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbTvResult>> DiscoverTvAsync(TmdbDiscoverTvQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(DiscoverTvAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreDiscoverTvAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbFindResult> FindWithOptionsAsync(string externalId, TmdbFindQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(FindWithOptionsAsync),
            (Client: this, externalId: externalId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreFindWithOptionsAsync(args.externalId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbCollectionSummary>> SearchCollectionsAsync(TmdbCollectionsQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchCollectionsAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchCollectionsAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbCompanySummary>> SearchCompaniesAsync(TmdbCompaniesQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchCompaniesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchCompaniesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbKeyword>> SearchKeywordsAsync(TmdbCompaniesQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchKeywordsAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchKeywordsAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbMovieResult>> SearchMoviesWithOptionsAsync(TmdbMovieSearchQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchMoviesWithOptionsAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchMoviesWithOptionsAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbMediaResult>> SearchMultiAsync(TmdbMultiQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchMultiAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchMultiAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbPersonResult>> SearchPeopleAsync(TmdbMultiQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchPeopleAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchPeopleAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbTvResult>> SearchTvWithOptionsAsync(TmdbTvSearchQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchTvWithOptionsAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchTvWithOptionsAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbMediaResult>> GetTrendingAllAsync(string timeWindow, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTrendingAllAsync),
            (Client: this, timeWindow: timeWindow, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTrendingAllAsync(args.timeWindow, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbMovieResult>> GetTrendingMoviesAsync(string timeWindow, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTrendingMoviesAsync),
            (Client: this, timeWindow: timeWindow, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTrendingMoviesAsync(args.timeWindow, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbPersonResult>> GetTrendingPeopleAsync(string timeWindow, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTrendingPeopleAsync),
            (Client: this, timeWindow: timeWindow, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTrendingPeopleAsync(args.timeWindow, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbTvResult>> GetTrendingTvAsync(string timeWindow, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTrendingTvAsync),
            (Client: this, timeWindow: timeWindow, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTrendingTvAsync(args.timeWindow, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbListItemStatusResponse> GetListItemStatusAsync(int listId, TmdbListItemStatusQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetListItemStatusAsync),
            (Client: this, listId: listId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetListItemStatusAsync(args.listId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbListResponse> GetListAsync(int listId, TmdbPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetListAsync),
            (Client: this, listId: listId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetListAsync(args.listId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbChangedItem>> GetMovieChangeListAsync(TmdbChangesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieChangeListAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieChangeListAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbMovieResult>> GetNowPlayingMoviesAsync(TmdbRegionalPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetNowPlayingMoviesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetNowPlayingMoviesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbMovieResult>> GetPopularMoviesAsync(TmdbRegionalPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPopularMoviesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPopularMoviesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbMovieResult>> GetTopRatedMoviesAsync(TmdbRegionalPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTopRatedMoviesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTopRatedMoviesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbMovieResult>> GetUpcomingMoviesAsync(TmdbRegionalPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetUpcomingMoviesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetUpcomingMoviesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbMovie> GetMovieWithOptionsAsync(int movieId, TmdbDetailsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieWithOptionsAsync),
            (Client: this, movieId: movieId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieWithOptionsAsync(args.movieId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbAlternativeTitles> GetMovieAlternativeTitlesWithOptionsAsync(int movieId, TmdbAlternativeTitlesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieAlternativeTitlesWithOptionsAsync),
            (Client: this, movieId: movieId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieAlternativeTitlesWithOptionsAsync(args.movieId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbChanges> GetMovieChangesAsync(int movieId, TmdbChangesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieChangesAsync),
            (Client: this, movieId: movieId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieChangesAsync(args.movieId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbCredits> GetMovieCreditsWithOptionsAsync(int movieId, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieCreditsWithOptionsAsync),
            (Client: this, movieId: movieId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieCreditsWithOptionsAsync(args.movieId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbImages> GetMovieImagesWithOptionsAsync(int movieId, TmdbImagesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieImagesWithOptionsAsync),
            (Client: this, movieId: movieId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieImagesWithOptionsAsync(args.movieId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbKeywords> GetMovieKeywordsAsync(string movieId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieKeywordsAsync),
            (Client: this, movieId: movieId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieKeywordsAsync(args.movieId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbMovie> GetLatestMovieAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetLatestMovieAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetLatestMovieAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbListSummary>> GetMovieListsAsync(int movieId, TmdbPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieListsAsync),
            (Client: this, movieId: movieId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieListsAsync(args.movieId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbMovieResult>> GetMovieRecommendationsAsync(int movieId, TmdbPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieRecommendationsAsync),
            (Client: this, movieId: movieId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieRecommendationsAsync(args.movieId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbReview>> GetMovieReviewsAsync(int movieId, TmdbPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieReviewsAsync),
            (Client: this, movieId: movieId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieReviewsAsync(args.movieId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbMovieResult>> GetSimilarMoviesAsync(int movieId, TmdbPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSimilarMoviesAsync),
            (Client: this, movieId: movieId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSimilarMoviesAsync(args.movieId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbVideos> GetMovieVideosAsync(int movieId, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieVideosAsync),
            (Client: this, movieId: movieId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieVideosAsync(args.movieId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbWatchProviders> GetMovieWatchProvidersAsync(int movieId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieWatchProvidersAsync),
            (Client: this, movieId: movieId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieWatchProvidersAsync(args.movieId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbChangedItem>> GetPersonChangeListAsync(TmdbChangesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPersonChangeListAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPersonChangeListAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbPersonResult>> GetPopularPeopleAsync(TmdbPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPopularPeopleAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPopularPeopleAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPerson> GetPersonAsync(int personId, TmdbDetailsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPersonAsync),
            (Client: this, personId: personId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPersonAsync(args.personId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbChanges> GetPersonChangesAsync(int personId, TmdbChangesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPersonChangesAsync),
            (Client: this, personId: personId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPersonChangesAsync(args.personId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPersonCredits> GetPersonCombinedCreditsAsync(string personId, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPersonCombinedCreditsAsync),
            (Client: this, personId: personId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPersonCombinedCreditsAsync(args.personId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbExternalIds> GetPersonExternalIdsAsync(int personId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPersonExternalIdsAsync),
            (Client: this, personId: personId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPersonExternalIdsAsync(args.personId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbImages> GetPersonImagesAsync(int personId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPersonImagesAsync),
            (Client: this, personId: personId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPersonImagesAsync(args.personId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPerson> GetLatestPersonAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetLatestPersonAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetLatestPersonAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPersonCredits> GetPersonMovieCreditsAsync(int personId, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPersonMovieCreditsAsync),
            (Client: this, personId: personId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPersonMovieCreditsAsync(args.personId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPersonCredits> GetPersonTvCreditsAsync(int personId, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPersonTvCreditsAsync),
            (Client: this, personId: personId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPersonTvCreditsAsync(args.personId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbTaggedImage>> GetPersonTaggedImagesAsync(int personId, TmdbPaginationQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPersonTaggedImagesAsync),
            (Client: this, personId: personId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPersonTaggedImagesAsync(args.personId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbTranslations> GetPersonTranslationsAsync(int personId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPersonTranslationsAsync),
            (Client: this, personId: personId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPersonTranslationsAsync(args.personId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbChangedItem>> GetTvChangeListAsync(TmdbChangesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvChangeListAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvChangeListAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbTvResult>> GetAiringTodayTvAsync(TmdbAiringTodayTvQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetAiringTodayTvAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetAiringTodayTvAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbTvResult>> GetOnTheAirTvAsync(TmdbAiringTodayTvQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetOnTheAirTvAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetOnTheAirTvAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbTvResult>> GetPopularTvAsync(TmdbPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetPopularTvAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetPopularTvAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbTvResult>> GetTopRatedTvAsync(TmdbPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTopRatedTvAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTopRatedTvAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbTv> GetTvWithOptionsAsync(int seriesId, TmdbDetailsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvWithOptionsAsync),
            (Client: this, seriesId: seriesId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvWithOptionsAsync(args.seriesId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbAggregateCredits> GetTvAggregateCreditsAsync(int seriesId, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvAggregateCreditsAsync),
            (Client: this, seriesId: seriesId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvAggregateCreditsAsync(args.seriesId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbChanges> GetTvChangesAsync(int seriesId, TmdbChangesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvChangesAsync),
            (Client: this, seriesId: seriesId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvChangesAsync(args.seriesId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbCredits> GetTvCreditsWithOptionsAsync(int seriesId, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvCreditsWithOptionsAsync),
            (Client: this, seriesId: seriesId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvCreditsWithOptionsAsync(args.seriesId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbTvEpisodeGroupsResponse> GetTvEpisodeGroupsAsync(int seriesId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvEpisodeGroupsAsync),
            (Client: this, seriesId: seriesId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvEpisodeGroupsAsync(args.seriesId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbImages> GetTvImagesWithOptionsAsync(int seriesId, TmdbImagesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvImagesWithOptionsAsync),
            (Client: this, seriesId: seriesId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvImagesWithOptionsAsync(args.seriesId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbKeywords> GetTvKeywordsAsync(int seriesId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvKeywordsAsync),
            (Client: this, seriesId: seriesId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvKeywordsAsync(args.seriesId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbTv> GetLatestTvAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetLatestTvAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetLatestTvAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbListSummary>> GetTvListsAsync(int seriesId, TmdbPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvListsAsync),
            (Client: this, seriesId: seriesId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvListsAsync(args.seriesId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbTvResult>> GetTvRecommendationsAsync(int seriesId, TmdbPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvRecommendationsAsync),
            (Client: this, seriesId: seriesId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvRecommendationsAsync(args.seriesId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbReview>> GetTvReviewsAsync(int seriesId, TmdbPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvReviewsAsync),
            (Client: this, seriesId: seriesId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvReviewsAsync(args.seriesId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbTvTheatricalScreeningsResponse> GetTvTheatricalScreeningsAsync(int seriesId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvTheatricalScreeningsAsync),
            (Client: this, seriesId: seriesId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvTheatricalScreeningsAsync(args.seriesId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbPage<TmdbTvResult>> GetSimilarTvAsync(string seriesId, TmdbPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSimilarTvAsync),
            (Client: this, seriesId: seriesId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSimilarTvAsync(args.seriesId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbVideos> GetTvVideosAsync(int seriesId, TmdbTvVideosQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvVideosAsync),
            (Client: this, seriesId: seriesId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvVideosAsync(args.seriesId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbWatchProviders> GetTvWatchProvidersAsync(int seriesId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvWatchProvidersAsync),
            (Client: this, seriesId: seriesId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvWatchProvidersAsync(args.seriesId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbSeason> GetSeasonWithOptionsAsync(int seriesId, int seasonNumber, TmdbDetailsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeasonWithOptionsAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeasonWithOptionsAsync(args.seriesId, args.seasonNumber, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbAggregateCredits> GetSeasonAggregateCreditsAsync(int seriesId, int seasonNumber, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeasonAggregateCreditsAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeasonAggregateCreditsAsync(args.seriesId, args.seasonNumber, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbChanges> GetSeasonChangesAsync(int seasonId, TmdbChangesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeasonChangesAsync),
            (Client: this, seasonId: seasonId, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeasonChangesAsync(args.seasonId, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbCredits> GetSeasonCreditsAsync(int seriesId, int seasonNumber, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeasonCreditsAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeasonCreditsAsync(args.seriesId, args.seasonNumber, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbExternalIds> GetSeasonExternalIdsAsync(int seriesId, int seasonNumber,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeasonExternalIdsAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeasonExternalIdsAsync(args.seriesId, args.seasonNumber, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbImages> GetSeasonImagesAsync(int seriesId, int seasonNumber, TmdbImagesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeasonImagesAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeasonImagesAsync(args.seriesId, args.seasonNumber, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbTranslations> GetSeasonTranslationsAsync(int seriesId, int seasonNumber,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeasonTranslationsAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeasonTranslationsAsync(args.seriesId, args.seasonNumber, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbVideos> GetSeasonVideosAsync(int seriesId, int seasonNumber, TmdbTvVideosQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeasonVideosAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeasonVideosAsync(args.seriesId, args.seasonNumber, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbWatchProviders> GetSeasonWatchProvidersAsync(int seriesId, int seasonNumber, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeasonWatchProvidersAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeasonWatchProvidersAsync(args.seriesId, args.seasonNumber, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbEpisode> GetEpisodeWithOptionsAsync(int seriesId, int seasonNumber, int episodeNumber, TmdbDetailsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeWithOptionsAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, episodeNumber: episodeNumber, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeWithOptionsAsync(args.seriesId, args.seasonNumber, args.episodeNumber, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbChanges> GetEpisodeChangesAsync(int episodeId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeChangesAsync),
            (Client: this, episodeId: episodeId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeChangesAsync(args.episodeId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbCredits> GetEpisodeCreditsAsync(int seriesId, int seasonNumber, int episodeNumber, TmdbLanguageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeCreditsAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, episodeNumber: episodeNumber, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeCreditsAsync(args.seriesId, args.seasonNumber, args.episodeNumber, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbExternalIds> GetEpisodeExternalIdsAsync(int seriesId, int seasonNumber, string episodeNumber,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeExternalIdsAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, episodeNumber: episodeNumber, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeExternalIdsAsync(args.seriesId, args.seasonNumber, args.episodeNumber, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbImages> GetEpisodeImagesAsync(int seriesId, int seasonNumber, int episodeNumber, TmdbImagesQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeImagesAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, episodeNumber: episodeNumber, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeImagesAsync(args.seriesId, args.seasonNumber, args.episodeNumber, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbTranslations> GetEpisodeTranslationsAsync(int seriesId, int seasonNumber, int episodeNumber,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeTranslationsAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, episodeNumber: episodeNumber, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeTranslationsAsync(args.seriesId, args.seasonNumber, args.episodeNumber, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbVideos> GetEpisodeVideosAsync(int seriesId, int seasonNumber, int episodeNumber, TmdbTvVideosQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeVideosAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, episodeNumber: episodeNumber, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeVideosAsync(args.seriesId, args.seasonNumber, args.episodeNumber, args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<TmdbEpisodeGroupResponse> GetEpisodeGroupAsync(string tvEpisodeGroupId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeGroupAsync),
            (Client: this, tvEpisodeGroupId: tvEpisodeGroupId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeGroupAsync(args.tvEpisodeGroupId, args.cancellationToken), cancellationToken);
}
