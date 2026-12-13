namespace Pons.Radarr;

public partial interface IRadarrClient
{
    /// <summary>Reads retained command snapshots; unknown states must not be interpreted as idle.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The unpaginated command array, distinct from download queue entries.</returns>
    Task<IReadOnlyList<RadarrCommand>> GetCommandsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads a retained command by ID.</summary>
    /// <param name="commandId">A positive provider command identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The command, or null for HTTP 404; absence does not establish completion.</returns>
    Task<RadarrCommand?> GetCommandAsync(int commandId, CancellationToken cancellationToken = default);

    /// <summary>Explicitly submits a file rescan for one movie.</summary>
    /// <remarks>Returns command acceptance, not completion. No search or monitoring command is submitted.
    /// Cancellation or a network failure after sending does not establish that the server rejected the command.</remarks>
    /// <param name="movieId">A positive movie identifier.</param>
    /// <param name="cancellationToken">Cancels waiting; it does not cancel the provider command.</param>
    /// <returns>The accepted command with an ID usable for subsequent status reads.</returns>
    Task<RadarrCommand> RescanMovieAsync(int movieId, CancellationToken cancellationToken = default);

    /// <summary>Explicitly sets monitoring for one movie using a narrow editor request.</summary>
    /// <remarks>Checks identity before writing and verifies the response. Unrelated movie settings are not sent.
    /// This is not an atomic stale-file check; an error after dispatch can leave the outcome uncertain.</remarks>
    /// <param name="movieId">A positive movie identifier.</param>
    /// <param name="monitored">The desired monitoring state.</param>
    /// <param name="cancellationToken">Cancels waiting without rolling back a server action.</param>
    /// <returns>The selected movie with an explicit matching monitoring value.</returns>
    Task<RadarrMovie> SetMovieMonitoredAsync(int movieId, bool monitored, CancellationToken cancellationToken = default);

    /// <summary>Explicitly sets monitoring for a nonempty selection of movies using one narrow write.</summary>
    /// <remarks>Each selected identity is checked before writing. Results must confirm exactly the selection.
    /// These snapshots do not provide atomic stale-file rejection or an all-or-nothing transaction guarantee.</remarks>
    /// <param name="movieIds">Distinct positive movie identifiers, copied before I/O.</param>
    /// <param name="monitored">The desired monitoring state.</param>
    /// <param name="cancellationToken">Cancels waiting without rolling back server actions.</param>
    /// <returns>The exact selected movies with explicit matching monitoring values, in server response order.</returns>
    Task<IReadOnlyList<RadarrMovie>> SetMoviesMonitoredAsync(IReadOnlyList<int> movieIds, bool monitored, CancellationToken cancellationToken = default);

    /// <summary>Explicitly requests cancellation of one queued command.</summary>
    /// <remarks>The provider atomically checks queue eligibility and can return HTTP 409 if the command
    /// is missing or already started. This does not stop running commands, undo their effects or cancel downloads.
    /// An uncertain transport outcome is not automatically retried.</remarks>
    /// <param name="commandId">A positive provider command ID selected by the caller.</param>
    /// <param name="cancellationToken">Cancels waiting, not an automatic command-cancellation trigger.</param>
    /// <returns>Completion of the explicit cancellation request; inspect command state separately when needed.</returns>
    Task CancelQueuedCommandAsync(int commandId, CancellationToken cancellationToken = default);
}
