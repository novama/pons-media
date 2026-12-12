namespace Pons.Tautulli;

/// <summary>Read-only monitoring and library operations supported by the Tautulli client.</summary>
public interface ITautulliClient
{
    /// <summary>Reads the Tautulli server version and environment.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The server information.</returns>
    Task<TautulliServerInfo> GetServerInfoAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads current Plex playback activity and stream counts.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The current activity.</returns>
    Task<TautulliActivity> GetActivityAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads one page of playback history, ordered by date descending.</summary>
    /// <param name="query">Filters and paging, or null for the first 50 records.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The requested page and server-reported totals.</returns>
    Task<TautulliHistory> GetHistoryAsync(TautulliHistoryQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>Reads the Plex libraries known to Tautulli.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The libraries.</returns>
    Task<IReadOnlyList<TautulliLibrary>> GetLibrariesAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads the users with access to the Plex server.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The users.</returns>
    Task<IReadOnlyList<TautulliUser>> GetUsersAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads a bounded page of recently added media.</summary>
    /// <param name="start">The zero-based item offset.</param>
    /// <param name="count">The positive maximum item count; defaults to 50.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The requested recently added items.</returns>
    Task<TautulliRecentlyAdded> GetRecentlyAddedAsync(int start = 0, int count = 50,
        CancellationToken cancellationToken = default);

    /// <summary>Reads the metadata for a Plex media identifier.</summary>
    /// <param name="ratingKey">The nonblank Plex media identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The metadata. Missing media reported as an API failure throws TautulliException.</returns>
    Task<TautulliMediaItem> GetMetadataAsync(string ratingKey, CancellationToken cancellationToken = default);

    /// <summary>Reads watch-time statistics for a Plex library.</summary>
    /// <param name="sectionId">The nonblank Plex library identifier.</param>
    /// <param name="days">A nonnegative lookback, zero for all time, or null for the server's default periods.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>Watch-time totals for the requested periods.</returns>
    Task<IReadOnlyList<TautulliWatchTimeStats>> GetLibraryWatchTimeStatsAsync(string sectionId, int? days = null,
        CancellationToken cancellationToken = default);

    /// <summary>Reads watch-time statistics for a Plex user.</summary>
    /// <param name="userId">The nonblank Plex user identifier.</param>
    /// <param name="days">A nonnegative lookback, zero for all time, or null for the server's default periods.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>Watch-time totals for the requested periods.</returns>
    Task<IReadOnlyList<TautulliWatchTimeStats>> GetUserWatchTimeStatsAsync(string userId, int? days = null,
        CancellationToken cancellationToken = default);
}
