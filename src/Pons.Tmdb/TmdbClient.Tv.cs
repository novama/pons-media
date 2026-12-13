using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

public sealed partial class TmdbClient
{
    /// <summary>Reads /tv/changes using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbChangedItem>> CoreGetTvChangeListAsync(TmdbChangesQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbChangesQuery()).ToParameters(_options.Language);
        var path = "tv/changes";

        return GetV3Async(path, "/tv/changes", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbChangedItem, cancellationToken);
    }

    /// <summary>Reads /tv/airing_today using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbTvResult>> CoreGetAiringTodayTvAsync(TmdbAiringTodayTvQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbAiringTodayTvQuery()).ToParameters(_options.Language);
        var path = "tv/airing_today";

        return GetV3Async(path, "/tv/airing_today", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbTvResult, cancellationToken);
    }

    /// <summary>Reads /tv/on_the_air using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbTvResult>> CoreGetOnTheAirTvAsync(TmdbAiringTodayTvQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbAiringTodayTvQuery()).ToParameters(_options.Language);
        var path = "tv/on_the_air";

        return GetV3Async(path, "/tv/on_the_air", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbTvResult, cancellationToken);
    }

    /// <summary>Reads /tv/popular using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbTvResult>> CoreGetPopularTvAsync(TmdbPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbPageQuery()).ToParameters(_options.Language);
        var path = "tv/popular";

        return GetV3Async(path, "/tv/popular", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbTvResult, cancellationToken);
    }

    /// <summary>Reads /tv/top_rated using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbTvResult>> CoreGetTopRatedTvAsync(TmdbPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbPageQuery()).ToParameters(_options.Language);
        var path = "tv/top_rated";

        return GetV3Async(path, "/tv/top_rated", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbTvResult, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id} using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbTv> CoreGetTvWithOptionsAsync(int seriesId, TmdbDetailsQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        var parameters = (query ?? new TmdbDetailsQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

        return GetV3Async(path, "/tv/{series_id}", parameters,
                    TmdbJsonContext.Default.TmdbTv, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/aggregate_credits using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbAggregateCredits> CoreGetTvAggregateCreditsAsync(int seriesId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/aggregate_credits";

        return GetV3Async(path, "/tv/{series_id}/aggregate_credits", parameters,
                    TmdbJsonContext.Default.TmdbAggregateCredits, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/changes using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbChanges> CoreGetTvChangesAsync(int seriesId, TmdbChangesQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        var parameters = (query ?? new TmdbChangesQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/changes";

        return GetV3Async(path, "/tv/{series_id}/changes", parameters,
                    TmdbJsonContext.Default.TmdbChanges, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/credits using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbCredits> CoreGetTvCreditsWithOptionsAsync(int seriesId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/credits";

        return GetV3Async(path, "/tv/{series_id}/credits", parameters,
                    TmdbJsonContext.Default.TmdbCredits, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/episode_groups using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbTvEpisodeGroupsResponse> CoreGetTvEpisodeGroupsAsync(int seriesId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/episode_groups";

        return GetV3Async(path, "/tv/{series_id}/episode_groups", parameters,
                    TmdbJsonContext.Default.TmdbTvEpisodeGroupsResponse, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/images using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbImages> CoreGetTvImagesWithOptionsAsync(int seriesId, TmdbImagesQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        var parameters = (query ?? new TmdbImagesQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/images";

        return GetV3Async(path, "/tv/{series_id}/images", parameters,
                    TmdbJsonContext.Default.TmdbImages, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/keywords using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbKeywords> CoreGetTvKeywordsAsync(int seriesId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/keywords";

        return GetV3Async(path, "/tv/{series_id}/keywords", parameters,
                    TmdbJsonContext.Default.TmdbKeywords, cancellationToken);
    }

    /// <summary>Reads /tv/latest using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbTv> CoreGetLatestTvAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = "tv/latest";

        return GetV3Async(path, "/tv/latest", parameters,
                    TmdbJsonContext.Default.TmdbTv, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/lists using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbListSummary>> CoreGetTvListsAsync(int seriesId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        var parameters = (query ?? new TmdbPageQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/lists";

        return GetV3Async(path, "/tv/{series_id}/lists", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbListSummary, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/recommendations using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbTvResult>> CoreGetTvRecommendationsAsync(int seriesId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        var parameters = (query ?? new TmdbPageQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/recommendations";

        return GetV3Async(path, "/tv/{series_id}/recommendations", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbTvResult, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/reviews using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbReview>> CoreGetTvReviewsAsync(int seriesId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        var parameters = (query ?? new TmdbPageQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/reviews";

        return GetV3Async(path, "/tv/{series_id}/reviews", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbReview, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/screened_theatrically using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbTvTheatricalScreeningsResponse> CoreGetTvTheatricalScreeningsAsync(int seriesId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/screened_theatrically";

        return GetV3Async(path, "/tv/{series_id}/screened_theatrically", parameters,
                    TmdbJsonContext.Default.TmdbTvTheatricalScreeningsResponse, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/similar using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbTvResult>> CoreGetSimilarTvAsync(string seriesId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        TmdbRequestValidation.PathSegment(seriesId, nameof(seriesId));
        var parameters = (query ?? new TmdbPageQuery()).ToParameters(_options.Language);
        var path = $"tv/{Uri.EscapeDataString(seriesId)}/similar";

        return GetV3Async(path, "/tv/{series_id}/similar", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbTvResult, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/videos using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbVideos> CoreGetTvVideosAsync(int seriesId, TmdbTvVideosQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        var parameters = (query ?? new TmdbTvVideosQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/videos";

        return GetV3Async(path, "/tv/{series_id}/videos", parameters,
                    TmdbJsonContext.Default.TmdbVideos, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/watch/providers using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbWatchProviders> CoreGetTvWatchProvidersAsync(int seriesId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/watch/providers";

        return GetV3Async(path, "/tv/{series_id}/watch/providers", parameters,
                    TmdbJsonContext.Default.TmdbWatchProviders, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number} using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbSeason> CoreGetSeasonWithOptionsAsync(int seriesId, int seasonNumber, TmdbDetailsQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        var parameters = (query ?? new TmdbDetailsQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}", parameters,
                    TmdbJsonContext.Default.TmdbSeason, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number}/aggregate_credits using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbAggregateCredits> CoreGetSeasonAggregateCreditsAsync(int seriesId, int seasonNumber, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/aggregate_credits";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}/aggregate_credits", parameters,
                    TmdbJsonContext.Default.TmdbAggregateCredits, cancellationToken);
    }

    /// <summary>Reads /tv/season/{season_id}/changes using the documented v3 contract.</summary>
    /// <param name="seasonId">The season id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbChanges> CoreGetSeasonChangesAsync(int seasonId, TmdbChangesQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seasonId);
        var parameters = (query ?? new TmdbChangesQuery()).ToParameters(_options.Language);
        var path = $"tv/season/{seasonId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/changes";

        return GetV3Async(path, "/tv/season/{season_id}/changes", parameters,
                    TmdbJsonContext.Default.TmdbChanges, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number}/credits using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbCredits> CoreGetSeasonCreditsAsync(int seriesId, int seasonNumber, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/credits";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}/credits", parameters,
                    TmdbJsonContext.Default.TmdbCredits, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number}/external_ids using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbExternalIds> CoreGetSeasonExternalIdsAsync(int seriesId, int seasonNumber, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/external_ids";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}/external_ids", parameters,
                    TmdbJsonContext.Default.TmdbExternalIds, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number}/images using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbImages> CoreGetSeasonImagesAsync(int seriesId, int seasonNumber, TmdbImagesQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        var parameters = (query ?? new TmdbImagesQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/images";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}/images", parameters,
                    TmdbJsonContext.Default.TmdbImages, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number}/translations using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbTranslations> CoreGetSeasonTranslationsAsync(int seriesId, int seasonNumber, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/translations";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}/translations", parameters,
                    TmdbJsonContext.Default.TmdbTranslations, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number}/videos using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbVideos> CoreGetSeasonVideosAsync(int seriesId, int seasonNumber, TmdbTvVideosQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        var parameters = (query ?? new TmdbTvVideosQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/videos";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}/videos", parameters,
                    TmdbJsonContext.Default.TmdbVideos, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number}/watch/providers using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbWatchProviders> CoreGetSeasonWatchProvidersAsync(int seriesId, int seasonNumber, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/watch/providers";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}/watch/providers", parameters,
                    TmdbJsonContext.Default.TmdbWatchProviders, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number}/episode/{episode_number} using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="episodeNumber">The episode number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbEpisode> CoreGetEpisodeWithOptionsAsync(int seriesId, int seasonNumber, int episodeNumber, TmdbDetailsQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        ArgumentOutOfRangeException.ThrowIfNegative(episodeNumber);
        var parameters = (query ?? new TmdbDetailsQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/episode/{episodeNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}/episode/{episode_number}", parameters,
                    TmdbJsonContext.Default.TmdbEpisode, cancellationToken);
    }

    /// <summary>Reads /tv/episode/{episode_id}/changes using the documented v3 contract.</summary>
    /// <param name="episodeId">The episode id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbChanges> CoreGetEpisodeChangesAsync(int episodeId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(episodeId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"tv/episode/{episodeId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/changes";

        return GetV3Async(path, "/tv/episode/{episode_id}/changes", parameters,
                    TmdbJsonContext.Default.TmdbChanges, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number}/episode/{episode_number}/credits using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="episodeNumber">The episode number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbCredits> CoreGetEpisodeCreditsAsync(int seriesId, int seasonNumber, int episodeNumber, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        ArgumentOutOfRangeException.ThrowIfNegative(episodeNumber);
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/episode/{episodeNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/credits";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}/episode/{episode_number}/credits", parameters,
                    TmdbJsonContext.Default.TmdbCredits, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number}/episode/{episode_number}/external_ids using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="episodeNumber">The episode number.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbExternalIds> CoreGetEpisodeExternalIdsAsync(int seriesId, int seasonNumber, string episodeNumber, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        TmdbRequestValidation.PathSegment(episodeNumber, nameof(episodeNumber));
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/episode/{Uri.EscapeDataString(episodeNumber)}/external_ids";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}/episode/{episode_number}/external_ids", parameters,
                    TmdbJsonContext.Default.TmdbExternalIds, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number}/episode/{episode_number}/images using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="episodeNumber">The episode number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbImages> CoreGetEpisodeImagesAsync(int seriesId, int seasonNumber, int episodeNumber, TmdbImagesQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        ArgumentOutOfRangeException.ThrowIfNegative(episodeNumber);
        var parameters = (query ?? new TmdbImagesQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/episode/{episodeNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/images";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}/episode/{episode_number}/images", parameters,
                    TmdbJsonContext.Default.TmdbImages, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number}/episode/{episode_number}/translations using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="episodeNumber">The episode number.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbTranslations> CoreGetEpisodeTranslationsAsync(int seriesId, int seasonNumber, int episodeNumber, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        ArgumentOutOfRangeException.ThrowIfNegative(episodeNumber);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/episode/{episodeNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/translations";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}/episode/{episode_number}/translations", parameters,
                    TmdbJsonContext.Default.TmdbTranslations, cancellationToken);
    }

    /// <summary>Reads /tv/{series_id}/season/{season_number}/episode/{episode_number}/videos using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="episodeNumber">The episode number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbVideos> CoreGetEpisodeVideosAsync(int seriesId, int seasonNumber, int episodeNumber, TmdbTvVideosQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        ArgumentOutOfRangeException.ThrowIfNegative(episodeNumber);
        var parameters = (query ?? new TmdbTvVideosQuery()).ToParameters(_options.Language);
        var path = $"tv/{seriesId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/season/{seasonNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/episode/{episodeNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)}/videos";

        return GetV3Async(path, "/tv/{series_id}/season/{season_number}/episode/{episode_number}/videos", parameters,
                    TmdbJsonContext.Default.TmdbVideos, cancellationToken);
    }

    /// <summary>Reads /tv/episode_group/{tv_episode_group_id} using the documented v3 contract.</summary>
    /// <param name="tvEpisodeGroupId">The tv episode group id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbEpisodeGroupResponse> CoreGetEpisodeGroupAsync(string tvEpisodeGroupId, CancellationToken cancellationToken = default)
    {
        TmdbRequestValidation.PathSegment(tvEpisodeGroupId, nameof(tvEpisodeGroupId));
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"tv/episode_group/{Uri.EscapeDataString(tvEpisodeGroupId)}";

        return GetV3Async(path, "/tv/episode_group/{tv_episode_group_id}", parameters,
                    TmdbJsonContext.Default.TmdbEpisodeGroupResponse, cancellationToken);
    }
}
