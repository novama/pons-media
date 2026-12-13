namespace Pons.Sonarr;

public partial interface ISonarrClient
{
    /// <summary>Reads retained command snapshots; unknown states must not be interpreted as idle.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The unpaginated command array, distinct from download queue entries.</returns>
    Task<IReadOnlyList<SonarrCommand>> GetCommandsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads a retained command by ID.</summary>
    /// <param name="commandId">A positive provider command identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The command, or null for HTTP 404; absence does not establish completion.</returns>
    Task<SonarrCommand?> GetCommandAsync(int commandId, CancellationToken cancellationToken = default);

    /// <summary>Explicitly submits a file rescan for one series.</summary>
    /// <remarks>Returns command acceptance, not completion. No search or monitoring command is submitted.
    /// Cancellation or a network failure after sending does not establish that the server rejected the command.</remarks>
    /// <param name="seriesId">A positive series identifier.</param>
    /// <param name="cancellationToken">Cancels waiting; it does not cancel the provider command.</param>
    /// <returns>The accepted command with an ID usable for subsequent status reads.</returns>
    Task<SonarrCommand> RescanSeriesAsync(int seriesId, CancellationToken cancellationToken = default);

    /// <summary>Explicitly sets monitoring only for a nonempty selection of episodes.</summary>
    /// <remarks>Checks selection identity before writing and verifies the response. Series and future-episode
    /// monitoring are not modified. The caller selects all episodes sharing a file; no file lease is acquired.</remarks>
    /// <param name="episodeIds">Distinct positive episode identifiers; copied before the operation begins.</param>
    /// <param name="monitored">The desired monitoring state.</param>
    /// <param name="cancellationToken">Cancels waiting without rolling back a server action.</param>
    /// <returns>The exact selected episodes with explicit matching monitoring values.</returns>
    Task<IReadOnlyList<SonarrEpisode>> SetEpisodesMonitoredAsync(IReadOnlyList<int> episodeIds, bool monitored, CancellationToken cancellationToken = default);

    /// <summary>Explicitly requests cancellation of one queued command.</summary>
    /// <remarks>The provider atomically checks queue eligibility and can return HTTP 409 if the command
    /// is missing or already started. This does not stop running commands, undo their effects or cancel downloads.
    /// An uncertain transport outcome is not automatically retried.</remarks>
    /// <param name="commandId">A positive provider command ID selected by the caller.</param>
    /// <param name="cancellationToken">Cancels waiting, not an automatic command-cancellation trigger.</param>
    /// <returns>Completion of the explicit cancellation request; inspect command state separately when needed.</returns>
    Task CancelQueuedCommandAsync(int commandId, CancellationToken cancellationToken = default);
}
