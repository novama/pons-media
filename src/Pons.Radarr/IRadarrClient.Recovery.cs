namespace Pons.Radarr;

public partial interface IRadarrClient
{
    /// <summary>Reads installed movies matching a TMDB ID; does not search the remote catalog.</summary>
    /// <param name="tmdbId">A positive TMDB catalog identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>Matching library entries, or an empty list when absent.</returns>
    /// <exception cref="NotSupportedException">A custom client does not implement this operation.</exception>
    Task<IReadOnlyList<RadarrMovie>> GetMoviesByTmdbIdAsync(int tmdbId, CancellationToken cancellationToken = default) =>
        Task.FromException<IReadOnlyList<RadarrMovie>>(new NotSupportedException("This Radarr client does not support catalog ID filtering."));

    /// <summary>Explicitly marks a selected history download as failed.</summary>
    /// <remarks>The server can blocklist the release and trigger a new search according to its settings.
    /// Cancellation or a transport failure after dispatch leaves the outcome uncertain. No search command is submitted by this method.</remarks>
    /// <param name="historyId">A positive history identifier selected by the caller.</param>
    /// <param name="cancellationToken">Cancels waiting without undoing a server action.</param>
    /// <returns>Completion of the failure-marking request, not confirmation of a replacement download.</returns>
    /// <exception cref="NotSupportedException">A custom client does not implement this operation.</exception>
    Task MarkHistoryItemFailedAsync(int historyId, CancellationToken cancellationToken = default) =>
        Task.FromException(new NotSupportedException("This Radarr client does not support history failure marking."));

    /// <summary>Explicitly submits a search for selected movies.</summary>
    /// <remarks>No polling or history mutation is performed. A lost response can leave the submission outcome uncertain.</remarks>
    /// <param name="movieIds">A nonempty selection of distinct positive movie identifiers, copied before I/O.</param>
    /// <param name="cancellationToken">Cancels waiting without undoing a server action.</param>
    /// <returns>The accepted command identity; acceptance does not establish completion or a download.</returns>
    /// <exception cref="NotSupportedException">A custom client does not implement this operation.</exception>
    Task<RadarrCommand> SearchMoviesAsync(IReadOnlyList<int> movieIds, CancellationToken cancellationToken = default) =>
        Task.FromException<RadarrCommand>(new NotSupportedException("This Radarr client does not support search submissions."));
}
