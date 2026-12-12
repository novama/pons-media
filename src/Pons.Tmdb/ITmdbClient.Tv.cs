namespace Pons.Tmdb;

public partial interface ITmdbClient
{
    /// <summary>Reads /tv/changes using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbChangedItem>> GetTvChangeListAsync(TmdbChangesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/airing_today using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbTvResult>> GetAiringTodayTvAsync(TmdbAiringTodayTvQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/on_the_air using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbTvResult>> GetOnTheAirTvAsync(TmdbAiringTodayTvQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/popular using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbTvResult>> GetPopularTvAsync(TmdbPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/top_rated using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbTvResult>> GetTopRatedTvAsync(TmdbPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id} using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbTv> GetTvWithOptionsAsync(int seriesId, TmdbDetailsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/aggregate_credits using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbAggregateCredits> GetTvAggregateCreditsAsync(int seriesId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/changes using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbChanges> GetTvChangesAsync(int seriesId, TmdbChangesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/credits using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbCredits> GetTvCreditsWithOptionsAsync(int seriesId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/episode_groups using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbTvEpisodeGroupsResponse> GetTvEpisodeGroupsAsync(int seriesId, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/images using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbImages> GetTvImagesWithOptionsAsync(int seriesId, TmdbImagesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/keywords using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbKeywords> GetTvKeywordsAsync(int seriesId, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/latest using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbTv> GetLatestTvAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/lists using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbListSummary>> GetTvListsAsync(int seriesId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/recommendations using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbTvResult>> GetTvRecommendationsAsync(int seriesId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/reviews using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbReview>> GetTvReviewsAsync(int seriesId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/screened_theatrically using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbTvTheatricalScreeningsResponse> GetTvTheatricalScreeningsAsync(int seriesId, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/similar using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbTvResult>> GetSimilarTvAsync(string seriesId, TmdbPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/videos using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbVideos> GetTvVideosAsync(int seriesId, TmdbTvVideosQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/watch/providers using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbWatchProviders> GetTvWatchProvidersAsync(int seriesId, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number} using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbSeason> GetSeasonWithOptionsAsync(int seriesId, int seasonNumber, TmdbDetailsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number}/aggregate_credits using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbAggregateCredits> GetSeasonAggregateCreditsAsync(int seriesId, int seasonNumber, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/season/{season_id}/changes using the documented v3 contract.</summary>
    /// <param name="seasonId">The season id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbChanges> GetSeasonChangesAsync(int seasonId, TmdbChangesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number}/credits using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbCredits> GetSeasonCreditsAsync(int seriesId, int seasonNumber, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number}/external_ids using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbExternalIds> GetSeasonExternalIdsAsync(int seriesId, int seasonNumber, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number}/images using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbImages> GetSeasonImagesAsync(int seriesId, int seasonNumber, TmdbImagesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number}/translations using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbTranslations> GetSeasonTranslationsAsync(int seriesId, int seasonNumber, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number}/videos using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbVideos> GetSeasonVideosAsync(int seriesId, int seasonNumber, TmdbTvVideosQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number}/watch/providers using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbWatchProviders> GetSeasonWatchProvidersAsync(int seriesId, int seasonNumber, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number}/episode/{episode_number} using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="episodeNumber">The episode number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbEpisode> GetEpisodeWithOptionsAsync(int seriesId, int seasonNumber, int episodeNumber, TmdbDetailsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/episode/{episode_id}/changes using the documented v3 contract.</summary>
    /// <param name="episodeId">The episode id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbChanges> GetEpisodeChangesAsync(int episodeId, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number}/episode/{episode_number}/credits using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="episodeNumber">The episode number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbCredits> GetEpisodeCreditsAsync(int seriesId, int seasonNumber, int episodeNumber, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number}/episode/{episode_number}/external_ids using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="episodeNumber">The episode number.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbExternalIds> GetEpisodeExternalIdsAsync(int seriesId, int seasonNumber, string episodeNumber, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number}/episode/{episode_number}/images using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="episodeNumber">The episode number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbImages> GetEpisodeImagesAsync(int seriesId, int seasonNumber, int episodeNumber, TmdbImagesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number}/episode/{episode_number}/translations using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="episodeNumber">The episode number.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbTranslations> GetEpisodeTranslationsAsync(int seriesId, int seasonNumber, int episodeNumber, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/{series_id}/season/{season_number}/episode/{episode_number}/videos using the documented v3 contract.</summary>
    /// <param name="seriesId">The series id.</param>
    /// <param name="seasonNumber">The season number.</param>
    /// <param name="episodeNumber">The episode number.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbVideos> GetEpisodeVideosAsync(int seriesId, int seasonNumber, int episodeNumber, TmdbTvVideosQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /tv/episode_group/{tv_episode_group_id} using the documented v3 contract.</summary>
    /// <param name="tvEpisodeGroupId">The tv episode group id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbEpisodeGroupResponse> GetEpisodeGroupAsync(string tvEpisodeGroupId, CancellationToken cancellationToken = default);
}
