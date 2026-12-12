namespace Pons.Tmdb;

public partial interface ITmdbClient
{
    /// <summary>Reads /movie/changes using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbChangedItem>> GetMovieChangeListAsync(TmdbChangesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/now_playing using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbMovieResult>> GetNowPlayingMoviesAsync(TmdbRegionalPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/popular using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbMovieResult>> GetPopularMoviesAsync(TmdbRegionalPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/top_rated using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbMovieResult>> GetTopRatedMoviesAsync(TmdbRegionalPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/upcoming using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbMovieResult>> GetUpcomingMoviesAsync(TmdbRegionalPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/{movie_id} using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbMovie> GetMovieWithOptionsAsync(int movieId, TmdbDetailsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/{movie_id}/alternative_titles using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbAlternativeTitles> GetMovieAlternativeTitlesWithOptionsAsync(int movieId, TmdbAlternativeTitlesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/{movie_id}/changes using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbChanges> GetMovieChangesAsync(int movieId, TmdbChangesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/{movie_id}/credits using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbCredits> GetMovieCreditsWithOptionsAsync(int movieId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/{movie_id}/images using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbImages> GetMovieImagesWithOptionsAsync(int movieId, TmdbImagesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/{movie_id}/keywords using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbKeywords> GetMovieKeywordsAsync(string movieId, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/latest using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbMovie> GetLatestMovieAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/{movie_id}/lists using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbListSummary>> GetMovieListsAsync(int movieId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/{movie_id}/recommendations using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbMovieResult>> GetMovieRecommendationsAsync(int movieId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/{movie_id}/reviews using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbReview>> GetMovieReviewsAsync(int movieId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/{movie_id}/similar using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbMovieResult>> GetSimilarMoviesAsync(int movieId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/{movie_id}/videos using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbVideos> GetMovieVideosAsync(int movieId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /movie/{movie_id}/watch/providers using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbWatchProviders> GetMovieWatchProvidersAsync(int movieId, CancellationToken cancellationToken = default);
}
