namespace Pons.Tmdb;

public partial interface ITmdbClient
{
    /// <summary>Reads /discover/movie using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbMovieResult>> DiscoverMoviesAsync(TmdbDiscoverMoviesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /discover/tv using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbTvResult>> DiscoverTvAsync(TmdbDiscoverTvQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /find/{external_id} using the documented v3 contract.</summary>
    /// <param name="externalId">The external id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbFindResult> FindWithOptionsAsync(string externalId, TmdbFindQuery query, CancellationToken cancellationToken = default);

    /// <summary>Reads /search/collection using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbCollectionSummary>> SearchCollectionsAsync(TmdbCollectionsQuery query, CancellationToken cancellationToken = default);

    /// <summary>Reads /search/company using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbCompanySummary>> SearchCompaniesAsync(TmdbCompaniesQuery query, CancellationToken cancellationToken = default);

    /// <summary>Reads /search/keyword using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbKeyword>> SearchKeywordsAsync(TmdbCompaniesQuery query, CancellationToken cancellationToken = default);

    /// <summary>Reads /search/movie using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbMovieResult>> SearchMoviesWithOptionsAsync(TmdbMovieSearchQuery query, CancellationToken cancellationToken = default);

    /// <summary>Reads /search/multi using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbMediaResult>> SearchMultiAsync(TmdbMultiQuery query, CancellationToken cancellationToken = default);

    /// <summary>Reads /search/person using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbPersonResult>> SearchPeopleAsync(TmdbMultiQuery query, CancellationToken cancellationToken = default);

    /// <summary>Reads /search/tv using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbTvResult>> SearchTvWithOptionsAsync(TmdbTvSearchQuery query, CancellationToken cancellationToken = default);

    /// <summary>Reads /trending/all/{time_window} using the documented v3 contract.</summary>
    /// <param name="timeWindow">The time window.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbMediaResult>> GetTrendingAllAsync(string timeWindow, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /trending/movie/{time_window} using the documented v3 contract.</summary>
    /// <param name="timeWindow">The time window.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbMovieResult>> GetTrendingMoviesAsync(string timeWindow, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /trending/person/{time_window} using the documented v3 contract.</summary>
    /// <param name="timeWindow">The time window.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbPersonResult>> GetTrendingPeopleAsync(string timeWindow, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /trending/tv/{time_window} using the documented v3 contract.</summary>
    /// <param name="timeWindow">The time window.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbTvResult>> GetTrendingTvAsync(string timeWindow, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);
}
