namespace Pons.Radarr;

public partial interface IRadarrClient
{
    /// <summary>Reads queue counts and error/warning flags without refreshing downloads.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The server-reported queue summary.</returns>
    Task<RadarrQueueStatus> GetQueueStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads active and pending queue details. Without media filters, includes unmatched downloads.</summary>
    /// <param name="query">Optional resource and inclusion filters.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The unpaginated queue-detail array.</returns>
    Task<IReadOnlyList<RadarrQueueItem>> GetQueueDetailsAsync(RadarrQueueDetailsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads history at or after an explicit timestamp.</summary>
    /// <param name="query">The required inclusive timestamp and optional filters.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>History ordered by date; timestamps can repeat and no cursor is stored.</returns>
    Task<IReadOnlyList<RadarrHistoryItem>> GetHistorySinceAsync(RadarrHistorySinceQuery query, CancellationToken cancellationToken = default);
}
