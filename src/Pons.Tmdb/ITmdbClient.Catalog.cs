namespace Pons.Tmdb;

public partial interface ITmdbClient
{
    /// <summary>Reads /certification/movie/list using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbCertifications> GetMovieCertificationsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads /certification/tv/list using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbCertifications> GetTvCertificationsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads /collection/{collection_id} using the documented v3 contract.</summary>
    /// <param name="collectionId">The collection id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbCollectionDetails> GetCollectionAsync(int collectionId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /collection/{collection_id}/images using the documented v3 contract.</summary>
    /// <param name="collectionId">The collection id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbImages> GetCollectionImagesAsync(int collectionId, TmdbImagesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /collection/{collection_id}/translations using the documented v3 contract.</summary>
    /// <param name="collectionId">The collection id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbTranslations> GetCollectionTranslationsAsync(int collectionId, CancellationToken cancellationToken = default);

    /// <summary>Reads /company/{company_id} using the documented v3 contract.</summary>
    /// <param name="companyId">The company id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbCompany> GetCompanyAsync(int companyId, CancellationToken cancellationToken = default);

    /// <summary>Reads /company/{company_id}/alternative_names using the documented v3 contract.</summary>
    /// <param name="companyId">The company id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbCompanyAlternativeNamesResponse> GetCompanyAlternativeNamesAsync(int companyId, CancellationToken cancellationToken = default);

    /// <summary>Reads /company/{company_id}/images using the documented v3 contract.</summary>
    /// <param name="companyId">The company id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbImages> GetCompanyImagesAsync(int companyId, CancellationToken cancellationToken = default);

    /// <summary>Reads /configuration/countries using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<IReadOnlyList<TmdbCountry>> GetCountriesAsync(TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /configuration/jobs using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<IReadOnlyList<TmdbDepartment>> GetJobsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads /configuration/languages using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<IReadOnlyList<TmdbLanguage>> GetLanguagesAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads /configuration/primary_translations using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<IReadOnlyList<string>> GetPrimaryTranslationsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads /configuration/timezones using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<IReadOnlyList<TmdbTimezone>> GetTimezonesAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads /credit/{credit_id} using the documented v3 contract.</summary>
    /// <param name="creditId">The credit id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbCreditResponse> GetCreditAsync(string creditId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /genre/movie/list using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbMovieGenresResponse> GetMovieGenresWithOptionsAsync(TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /genre/tv/list using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbTvGenresResponse> GetTvGenresWithOptionsAsync(TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /keyword/{keyword_id} using the documented v3 contract.</summary>
    /// <param name="keywordId">The keyword id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbKeyword> GetKeywordAsync(int keywordId, CancellationToken cancellationToken = default);

    /// <summary>Reads /keyword/{keyword_id}/movies using the documented v3 contract.</summary>
    /// <param name="keywordId">The keyword id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <remarks>Deprecated upstream. Prefer DiscoverMoviesAsync with WithKeywords.</remarks>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbMovieResult>> GetKeywordMoviesAsync(string keywordId, TmdbKeywordMoviesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /network/{network_id} using the documented v3 contract.</summary>
    /// <param name="networkId">The network id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbNetwork> GetNetworkAsync(int networkId, CancellationToken cancellationToken = default);

    /// <summary>Reads /network/{network_id}/alternative_names using the documented v3 contract.</summary>
    /// <param name="networkId">The network id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbNetworkAlternativeNamesResponse> GetNetworkAlternativeNamesAsync(int networkId, CancellationToken cancellationToken = default);

    /// <summary>Reads /network/{network_id}/images using the documented v3 contract.</summary>
    /// <param name="networkId">The network id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbImages> GetNetworkImagesAsync(int networkId, CancellationToken cancellationToken = default);

    /// <summary>Reads /review/{review_id} using the documented v3 contract.</summary>
    /// <param name="reviewId">The review id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbReview> GetReviewAsync(string reviewId, CancellationToken cancellationToken = default);

    /// <summary>Reads /watch/providers/regions using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbRegions> GetWatchRegionsAsync(TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /watch/providers/movie using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbProviderCatalog> GetMovieWatchProviderListAsync(TmdbMovieWatchProviderListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /watch/providers/tv using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbProviderCatalog> GetTvWatchProviderListAsync(TmdbMovieWatchProviderListQuery? query = null, CancellationToken cancellationToken = default);
}
