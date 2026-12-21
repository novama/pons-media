namespace Pons.Radarr;

public sealed partial class RadarrClient
{
    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrMovie>> GetMoviesByTmdbIdAsync(int tmdbId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMoviesByTmdbIdAsync),
            (Client: this, tmdbId: tmdbId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMoviesByTmdbIdAsync(args.tmdbId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task MarkHistoryItemFailedAsync(int historyId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(MarkHistoryItemFailedAsync),
            (Client: this, historyId: historyId, cancellationToken: cancellationToken),
            static args => args.Client.CoreMarkHistoryItemFailedAsync(args.historyId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrCommand> SearchMoviesAsync(IReadOnlyList<int> movieIds,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchMoviesAsync),
            (Client: this, movieIds: movieIds, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchMoviesAsync(args.movieIds, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task CancelQueuedCommandAsync(int commandId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(CancelQueuedCommandAsync),
            (Client: this, commandId: commandId, cancellationToken: cancellationToken),
            static args => args.Client.CoreCancelQueuedCommandAsync(args.commandId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrMovie>> GetCalendarAsync(RadarrCalendarQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCalendarAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCalendarAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrDiskSpace>> GetDiskSpaceAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetDiskSpaceAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetDiskSpaceAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrCustomFormat>> GetCustomFormatsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCustomFormatsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCustomFormatsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrQualityDefinition>> GetQualityDefinitionsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetQualityDefinitionsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetQualityDefinitionsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrCollectionDetails>> GetCollectionsAsync(int? tmdbId = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCollectionsAsync),
            (Client: this, tmdbId: tmdbId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCollectionsAsync(args.tmdbId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrCollectionDetails?> GetCollectionAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCollectionAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCollectionAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrSystemStatus> GetSystemStatusAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSystemStatusAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSystemStatusAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrHealthIssue>> GetHealthAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetHealthAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetHealthAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrQualityProfile>> GetQualityProfilesAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetQualityProfilesAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetQualityProfilesAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrRootFolder>> GetRootFoldersAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetRootFoldersAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetRootFoldersAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrTag>> GetTagsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTagsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTagsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrMovie>> GetMoviesAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMoviesAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMoviesAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrMovie?> GetMovieAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrMovie>> LookupMoviesAsync(string term,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(LookupMoviesAsync),
            (Client: this, term: term, cancellationToken: cancellationToken),
            static args => args.Client.CoreLookupMoviesAsync(args.term, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrPage<RadarrQueueItem>> GetQueueAsync(int page = 1, int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetQueueAsync),
            (Client: this, page: page, pageSize: pageSize, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetQueueAsync(args.page, args.pageSize, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrPage<RadarrHistoryItem>> GetHistoryAsync(int page = 1, int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetHistoryAsync),
            (Client: this, page: page, pageSize: pageSize, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetHistoryAsync(args.page, args.pageSize, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrQueueStatus> GetQueueStatusAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetQueueStatusAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetQueueStatusAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrQueueItem>> GetQueueDetailsAsync(RadarrQueueDetailsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetQueueDetailsAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetQueueDetailsAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrHistoryItem>> GetHistorySinceAsync(RadarrHistorySinceQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetHistorySinceAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetHistorySinceAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrCommand>> GetCommandsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCommandsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCommandsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrCommand?> GetCommandAsync(int commandId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCommandAsync),
            (Client: this, commandId: commandId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCommandAsync(args.commandId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrCommand> RescanMovieAsync(int movieId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(RescanMovieAsync),
            (Client: this, movieId: movieId, cancellationToken: cancellationToken),
            static args => args.Client.CoreRescanMovieAsync(args.movieId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrMovie> SetMovieMonitoredAsync(int movieId, bool monitored,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SetMovieMonitoredAsync),
            (Client: this, movieId: movieId, monitored: monitored, cancellationToken: cancellationToken),
            static args => args.Client.CoreSetMovieMonitoredAsync(args.movieId, args.monitored, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrMovie>> SetMoviesMonitoredAsync(IReadOnlyList<int> movieIds, bool monitored,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SetMoviesMonitoredAsync),
            (Client: this, movieIds: movieIds, monitored: monitored, cancellationToken: cancellationToken),
            static args => args.Client.CoreSetMoviesMonitoredAsync(args.movieIds, args.monitored, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrPage<RadarrQueueItem>> GetQueuePageAsync(RadarrQueueQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetQueuePageAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetQueuePageAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrPage<RadarrHistoryItem>> GetHistoryPageAsync(RadarrHistoryQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetHistoryPageAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetHistoryPageAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrPage<RadarrMovie>> GetMissingMoviesAsync(RadarrWantedQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMissingMoviesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMissingMoviesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrPage<RadarrMovie>> GetUpgradeNeededMoviesAsync(RadarrWantedQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetUpgradeNeededMoviesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetUpgradeNeededMoviesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrMovieFile>> GetMovieFilesAsync(int movieId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieFilesAsync),
            (Client: this, movieId: movieId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieFilesAsync(args.movieId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<RadarrMovieFile?> GetMovieFileAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieFileAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieFileAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<RadarrMovieFile>> GetMovieFilesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieFilesByIdsAsync),
            (Client: this, ids: ids, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieFilesByIdsAsync(args.ids, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<RadarrQueueItem> EnumerateQueueAsync(RadarrQueueQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateQueueAsync), CoreEnumerateQueueAsync(query, maxPages, cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<RadarrHistoryItem> EnumerateHistoryAsync(RadarrHistoryQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateHistoryAsync), CoreEnumerateHistoryAsync(query, maxPages, cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<RadarrMovie> EnumerateMissingMoviesAsync(RadarrWantedQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateMissingMoviesAsync), CoreEnumerateMissingMoviesAsync(query, maxPages, cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<RadarrMovie> EnumerateUpgradeNeededMoviesAsync(RadarrWantedQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateUpgradeNeededMoviesAsync), CoreEnumerateUpgradeNeededMoviesAsync(query, maxPages, cancellationToken), cancellationToken);
}
