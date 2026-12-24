namespace Pons.Sonarr;

public partial interface ISonarrClient
{
    /// <summary>Reads installed series matching a TVDB ID; does not search the remote catalog.</summary>
    /// <param name="tvdbId">A positive TVDB catalog identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>Matching library entries, or an empty list when absent.</returns>
    /// <exception cref="NotSupportedException">A custom client does not implement this operation.</exception>
    Task<IReadOnlyList<SonarrSeries>> GetSeriesByTvdbIdAsync(int tvdbId, CancellationToken cancellationToken = default) =>
        Task.FromException<IReadOnlyList<SonarrSeries>>(new NotSupportedException("This Sonarr client does not support catalog ID filtering."));

    /// <summary>Explicitly marks a selected history download as failed.</summary>
    /// <remarks>The server can blocklist the release and trigger a new search according to its settings.
    /// A season pack can have one grabbed history record per episode with the same download ID.
    /// Marking one such record as failed can fail the shared download for all those episodes.
    /// Cancellation or a transport failure after dispatch leaves the outcome uncertain. No search command is submitted by this method.</remarks>
    /// <param name="historyId">A positive history identifier selected by the caller.</param>
    /// <param name="cancellationToken">Cancels waiting without undoing a server action.</param>
    /// <returns>Completion of the failure-marking request, not confirmation of a replacement download.</returns>
    /// <exception cref="NotSupportedException">A custom client does not implement this operation.</exception>
    Task MarkHistoryItemFailedAsync(int historyId, CancellationToken cancellationToken = default) =>
        Task.FromException(new NotSupportedException("This Sonarr client does not support history failure marking."));

    /// <summary>Searches each selected episode independently, regardless of series or episode monitoring.</summary>
    /// <remarks>No polling or history mutation is performed. A lost response can leave the submission outcome uncertain.</remarks>
    /// <param name="episodeIds">A nonempty selection of distinct positive episode identifiers, copied before I/O.</param>
    /// <param name="cancellationToken">Cancels waiting without undoing a server action.</param>
    /// <returns>The accepted command identity; acceptance does not establish completion or a download.</returns>
    /// <exception cref="NotSupportedException">A custom client does not implement this operation.</exception>
    Task<SonarrCommand> SearchEpisodesAsync(IReadOnlyList<int> episodeIds, CancellationToken cancellationToken = default) =>
        Task.FromException<SonarrCommand>(new NotSupportedException("This Sonarr client does not support search submissions."));

    /// <summary>Submits a search for one season, including season zero for specials.</summary>
    /// <remarks>Release selection requires the series and all matched episodes to be monitored.
    /// A lost response can leave the submission outcome uncertain.</remarks>
    /// <param name="seriesId">A positive series identifier.</param>
    /// <param name="seasonNumber">A nonnegative season number; zero selects specials.</param>
    /// <param name="cancellationToken">Cancels waiting without undoing a server action.</param>
    /// <returns>The accepted command identity; acceptance does not establish completion or a download.</returns>
    /// <exception cref="NotSupportedException">A custom client does not implement this operation.</exception>
    Task<SonarrCommand> SearchSeasonAsync(int seriesId, int seasonNumber, CancellationToken cancellationToken = default) =>
        Task.FromException<SonarrCommand>(new NotSupportedException("This Sonarr client does not support season search submissions."));
}
