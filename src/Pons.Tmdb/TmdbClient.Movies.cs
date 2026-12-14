using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

public sealed partial class TmdbClient
{
    /// <summary>Reads /movie/changes using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbChangedItem>> CoreGetMovieChangeListAsync(TmdbChangesQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbChangesQuery()).ToParameters(_options.Language);
        var path = "movie/changes";

        return GetV3Async(path, "/movie/changes", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbChangedItem, cancellationToken);
    }

    /// <summary>Reads /movie/now_playing using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbMovieResult>> CoreGetNowPlayingMoviesAsync(TmdbRegionalPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbRegionalPageQuery()).ToParameters(_options.Language);
        var path = "movie/now_playing";

        return GetV3Async(path, "/movie/now_playing", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbMovieResult, cancellationToken);
    }

    /// <summary>Reads /movie/popular using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbMovieResult>> CoreGetPopularMoviesAsync(TmdbRegionalPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbRegionalPageQuery()).ToParameters(_options.Language);
        var path = "movie/popular";

        return GetV3Async(path, "/movie/popular", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbMovieResult, cancellationToken);
    }

    /// <summary>Reads /movie/top_rated using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbMovieResult>> CoreGetTopRatedMoviesAsync(TmdbRegionalPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbRegionalPageQuery()).ToParameters(_options.Language);
        var path = "movie/top_rated";

        return GetV3Async(path, "/movie/top_rated", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbMovieResult, cancellationToken);
    }

    /// <summary>Reads /movie/upcoming using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbMovieResult>> CoreGetUpcomingMoviesAsync(TmdbRegionalPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbRegionalPageQuery()).ToParameters(_options.Language);
        var path = "movie/upcoming";

        return GetV3Async(path, "/movie/upcoming", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbMovieResult, cancellationToken);
    }

    /// <summary>Reads /movie/{movie_id} using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbMovie> CoreGetMovieWithOptionsAsync(int movieId, TmdbDetailsQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        var parameters = (query ?? new TmdbDetailsQuery()).ToParameters(_options.Language);
        var path = $"movie/{movieId.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

        return GetV3Async(path, "/movie/{movie_id}", parameters,
                    TmdbJsonContext.Default.TmdbMovie, cancellationToken);
    }

    /// <summary>Reads /movie/{movie_id}/alternative_titles using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbAlternativeTitles> CoreGetMovieAlternativeTitlesWithOptionsAsync(int movieId, TmdbAlternativeTitlesQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        var parameters = (query ?? new TmdbAlternativeTitlesQuery()).ToParameters(_options.Language);
        var path = $"movie/{movieId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/alternative_titles";

        return GetV3Async(path, "/movie/{movie_id}/alternative_titles", parameters,
                    TmdbJsonContext.Default.TmdbAlternativeTitles, cancellationToken);
    }

    /// <summary>Reads /movie/{movie_id}/changes using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbChanges> CoreGetMovieChangesAsync(int movieId, TmdbChangesQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        var parameters = (query ?? new TmdbChangesQuery()).ToParameters(_options.Language);
        var path = $"movie/{movieId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/changes";

        return GetV3Async(path, "/movie/{movie_id}/changes", parameters,
                    TmdbJsonContext.Default.TmdbChanges, cancellationToken);
    }

    /// <summary>Reads /movie/{movie_id}/credits using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbCredits> CoreGetMovieCreditsWithOptionsAsync(int movieId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"movie/{movieId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/credits";

        return GetV3Async(path, "/movie/{movie_id}/credits", parameters,
                    TmdbJsonContext.Default.TmdbCredits, cancellationToken);
    }

    /// <summary>Reads /movie/{movie_id}/images using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbImages> CoreGetMovieImagesWithOptionsAsync(int movieId, TmdbImagesQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        var parameters = (query ?? new TmdbImagesQuery()).ToParameters(_options.Language);
        var path = $"movie/{movieId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/images";

        return GetV3Async(path, "/movie/{movie_id}/images", parameters,
                    TmdbJsonContext.Default.TmdbImages, cancellationToken);
    }

    /// <summary>Reads /movie/{movie_id}/keywords using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbKeywords> CoreGetMovieKeywordsAsync(string movieId, CancellationToken cancellationToken = default)
    {
        TmdbRequestValidation.PathSegment(movieId, nameof(movieId));
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"movie/{Uri.EscapeDataString(movieId)}/keywords";

        return GetV3Async(path, "/movie/{movie_id}/keywords", parameters,
                    TmdbJsonContext.Default.TmdbKeywords, cancellationToken);
    }

    /// <summary>Reads /movie/latest using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbMovie> CoreGetLatestMovieAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = "movie/latest";

        return GetV3Async(path, "/movie/latest", parameters,
                    TmdbJsonContext.Default.TmdbMovie, cancellationToken);
    }

    /// <summary>Reads /movie/{movie_id}/lists using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbListSummary>> CoreGetMovieListsAsync(int movieId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        var parameters = (query ?? new TmdbPageQuery()).ToParameters(_options.Language);
        var path = $"movie/{movieId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/lists";

        return GetV3Async(path, "/movie/{movie_id}/lists", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbListSummary, cancellationToken);
    }

    /// <summary>Reads /movie/{movie_id}/recommendations using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbMovieResult>> CoreGetMovieRecommendationsAsync(int movieId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        var parameters = (query ?? new TmdbPageQuery()).ToParameters(_options.Language);
        var path = $"movie/{movieId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/recommendations";

        return GetV3Async(path, "/movie/{movie_id}/recommendations", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbMovieResult, cancellationToken);
    }

    /// <summary>Reads /movie/{movie_id}/reviews using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbReview>> CoreGetMovieReviewsAsync(int movieId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        var parameters = (query ?? new TmdbPageQuery()).ToParameters(_options.Language);
        var path = $"movie/{movieId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/reviews";

        return GetV3Async(path, "/movie/{movie_id}/reviews", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbReview, cancellationToken);
    }

    /// <summary>Reads /movie/{movie_id}/similar using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbMovieResult>> CoreGetSimilarMoviesAsync(int movieId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        var parameters = (query ?? new TmdbPageQuery()).ToParameters(_options.Language);
        var path = $"movie/{movieId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/similar";

        return GetV3Async(path, "/movie/{movie_id}/similar", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbMovieResult, cancellationToken);
    }

    /// <summary>Reads /movie/{movie_id}/videos using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbVideos> CoreGetMovieVideosAsync(int movieId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"movie/{movieId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/videos";

        return GetV3Async(path, "/movie/{movie_id}/videos", parameters,
                    TmdbJsonContext.Default.TmdbVideos, cancellationToken);
    }

    /// <summary>Reads /movie/{movie_id}/watch/providers using the documented v3 contract.</summary>
    /// <param name="movieId">The movie id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbWatchProviders> CoreGetMovieWatchProvidersAsync(int movieId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"movie/{movieId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/watch/providers";

        return GetV3Async(path, "/movie/{movie_id}/watch/providers", parameters,
                    TmdbJsonContext.Default.TmdbWatchProviders, cancellationToken);
    }
}
