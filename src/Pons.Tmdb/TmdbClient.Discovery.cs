using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

public sealed partial class TmdbClient
{
    /// <summary>Reads /discover/movie using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbMovieResult>> CoreDiscoverMoviesAsync(TmdbDiscoverMoviesQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbDiscoverMoviesQuery()).ToParameters(_options.Language);
        var path = "discover/movie";

        return GetV3Async(path, "/discover/movie", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbMovieResult, cancellationToken);
    }

    /// <summary>Reads /discover/tv using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbTvResult>> CoreDiscoverTvAsync(TmdbDiscoverTvQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbDiscoverTvQuery()).ToParameters(_options.Language);
        var path = "discover/tv";

        return GetV3Async(path, "/discover/tv", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbTvResult, cancellationToken);
    }

    /// <summary>Reads /find/{external_id} using the documented v3 contract.</summary>
    /// <param name="externalId">The external id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbFindResult> CoreFindWithOptionsAsync(string externalId, TmdbFindQuery query, CancellationToken cancellationToken = default)
    {
        TmdbRequestValidation.PathSegment(externalId, nameof(externalId));
        ArgumentNullException.ThrowIfNull(query);
        var parameters = query.ToParameters(_options.Language);
        var path = $"find/{Uri.EscapeDataString(externalId)}";

        return GetV3Async(path, "/find/{external_id}", parameters,
                    TmdbJsonContext.Default.TmdbFindResult, cancellationToken);
    }

    /// <summary>Reads /search/collection using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbCollectionSummary>> CoreSearchCollectionsAsync(TmdbCollectionsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var parameters = query.ToParameters(_options.Language);
        var path = "search/collection";

        return GetV3Async(path, "/search/collection", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbCollectionSummary, cancellationToken);
    }

    /// <summary>Reads /search/company using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbCompanySummary>> CoreSearchCompaniesAsync(TmdbCompaniesQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var parameters = query.ToParameters(_options.Language);
        var path = "search/company";

        return GetV3Async(path, "/search/company", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbCompanySummary, cancellationToken);
    }

    /// <summary>Reads /search/keyword using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbKeyword>> CoreSearchKeywordsAsync(TmdbCompaniesQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var parameters = query.ToParameters(_options.Language);
        var path = "search/keyword";

        return GetV3Async(path, "/search/keyword", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbKeyword, cancellationToken);
    }

    /// <summary>Reads /search/movie using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbMovieResult>> CoreSearchMoviesWithOptionsAsync(TmdbMovieSearchQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var parameters = query.ToParameters(_options.Language);
        var path = "search/movie";

        return GetV3Async(path, "/search/movie", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbMovieResult, cancellationToken);
    }

    /// <summary>Reads /search/multi using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbMediaResult>> CoreSearchMultiAsync(TmdbMultiQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var parameters = query.ToParameters(_options.Language);
        var path = "search/multi";

        return GetV3Async(path, "/search/multi", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbMediaResult, cancellationToken);
    }

    /// <summary>Reads /search/person using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbPersonResult>> CoreSearchPeopleAsync(TmdbMultiQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var parameters = query.ToParameters(_options.Language);
        var path = "search/person";

        return GetV3Async(path, "/search/person", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbPersonResult, cancellationToken);
    }

    /// <summary>Reads /search/tv using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbTvResult>> CoreSearchTvWithOptionsAsync(TmdbTvSearchQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var parameters = query.ToParameters(_options.Language);
        var path = "search/tv";

        return GetV3Async(path, "/search/tv", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbTvResult, cancellationToken);
    }

    /// <summary>Reads /trending/all/{time_window} using the documented v3 contract.</summary>
    /// <param name="timeWindow">The time window.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbMediaResult>> CoreGetTrendingAllAsync(string timeWindow, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        TmdbRequestValidation.PathSegment(timeWindow, nameof(timeWindow));
        TmdbRequestValidation.Choice(timeWindow, nameof(timeWindow), "day", "week");
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"trending/all/{Uri.EscapeDataString(timeWindow)}";

        return GetV3Async(path, "/trending/all/{time_window}", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbMediaResult, cancellationToken);
    }

    /// <summary>Reads /trending/movie/{time_window} using the documented v3 contract.</summary>
    /// <param name="timeWindow">The time window.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbMovieResult>> CoreGetTrendingMoviesAsync(string timeWindow, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        TmdbRequestValidation.PathSegment(timeWindow, nameof(timeWindow));
        TmdbRequestValidation.Choice(timeWindow, nameof(timeWindow), "day", "week");
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"trending/movie/{Uri.EscapeDataString(timeWindow)}";

        return GetV3Async(path, "/trending/movie/{time_window}", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbMovieResult, cancellationToken);
    }

    /// <summary>Reads /trending/person/{time_window} using the documented v3 contract.</summary>
    /// <param name="timeWindow">The time window.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbPersonResult>> CoreGetTrendingPeopleAsync(string timeWindow, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        TmdbRequestValidation.PathSegment(timeWindow, nameof(timeWindow));
        TmdbRequestValidation.Choice(timeWindow, nameof(timeWindow), "day", "week");
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"trending/person/{Uri.EscapeDataString(timeWindow)}";

        return GetV3Async(path, "/trending/person/{time_window}", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbPersonResult, cancellationToken);
    }

    /// <summary>Reads /trending/tv/{time_window} using the documented v3 contract.</summary>
    /// <param name="timeWindow">The time window.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbTvResult>> CoreGetTrendingTvAsync(string timeWindow, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        TmdbRequestValidation.PathSegment(timeWindow, nameof(timeWindow));
        TmdbRequestValidation.Choice(timeWindow, nameof(timeWindow), "day", "week");
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"trending/tv/{Uri.EscapeDataString(timeWindow)}";

        return GetV3Async(path, "/trending/tv/{time_window}", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbTvResult, cancellationToken);
    }
}
