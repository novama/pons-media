namespace Pons.Sonarr;

public partial interface ISonarrClient
{
    /// <summary>Reads queue counts and error/warning flags without refreshing downloads.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The server-reported queue summary.</returns>
    Task<SonarrQueueStatus> GetQueueStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads active and pending queue details. Without media filters, includes unmatched downloads.</summary>
    /// <param name="query">Optional resource and inclusion filters.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The unpaginated queue-detail array.</returns>
    Task<IReadOnlyList<SonarrQueueItem>> GetQueueDetailsAsync(SonarrQueueDetailsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads history at or after an explicit timestamp.</summary>
    /// <param name="query">The required inclusive timestamp and optional filters.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>History ordered by date; timestamps can repeat and no cursor is stored.</returns>
    Task<IReadOnlyList<SonarrHistoryItem>> GetHistorySinceAsync(SonarrHistorySinceQuery query, CancellationToken cancellationToken = default);
}
