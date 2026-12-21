namespace Pons.Sonarr;

public sealed partial class SonarrClient
{
    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrSeries>> GetSeriesByTvdbIdAsync(int tvdbId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeriesByTvdbIdAsync),
            (Client: this, tvdbId: tvdbId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeriesByTvdbIdAsync(args.tvdbId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task MarkHistoryItemFailedAsync(int historyId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(MarkHistoryItemFailedAsync),
            (Client: this, historyId: historyId, cancellationToken: cancellationToken),
            static args => args.Client.CoreMarkHistoryItemFailedAsync(args.historyId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrCommand> SearchEpisodesAsync(IReadOnlyList<int> episodeIds,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchEpisodesAsync),
            (Client: this, episodeIds: episodeIds, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchEpisodesAsync(args.episodeIds, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrCommand> SearchSeasonAsync(int seriesId, int seasonNumber,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchSeasonAsync),
            (Client: this, seriesId: seriesId, seasonNumber: seasonNumber, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchSeasonAsync(args.seriesId, args.seasonNumber, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task CancelQueuedCommandAsync(int commandId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(CancelQueuedCommandAsync),
            (Client: this, commandId: commandId, cancellationToken: cancellationToken),
            static args => args.Client.CoreCancelQueuedCommandAsync(args.commandId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrEpisode>> GetCalendarAsync(SonarrCalendarQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCalendarAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCalendarAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrDiskSpace>> GetDiskSpaceAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetDiskSpaceAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetDiskSpaceAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrCustomFormat>> GetCustomFormatsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCustomFormatsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCustomFormatsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrQualityDefinition>> GetQualityDefinitionsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetQualityDefinitionsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetQualityDefinitionsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrSystemStatus> GetSystemStatusAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSystemStatusAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSystemStatusAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrHealthIssue>> GetHealthAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetHealthAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetHealthAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrQualityProfile>> GetQualityProfilesAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetQualityProfilesAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetQualityProfilesAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrRootFolder>> GetRootFoldersAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetRootFoldersAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetRootFoldersAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrTag>> GetTagsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTagsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTagsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrSeries>> GetAllSeriesAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetAllSeriesAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetAllSeriesAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrSeries?> GetSeriesAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeriesAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeriesAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrSeries>> LookupSeriesAsync(string term,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(LookupSeriesAsync),
            (Client: this, term: term, cancellationToken: cancellationToken),
            static args => args.Client.CoreLookupSeriesAsync(args.term, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrEpisode>> GetEpisodesAsync(int seriesId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodesAsync),
            (Client: this, seriesId: seriesId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodesAsync(args.seriesId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrEpisode?> GetEpisodeAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrPage<SonarrQueueItem>> GetQueueAsync(int page = 1, int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetQueueAsync),
            (Client: this, page: page, pageSize: pageSize, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetQueueAsync(args.page, args.pageSize, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrPage<SonarrHistoryItem>> GetHistoryAsync(int page = 1, int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetHistoryAsync),
            (Client: this, page: page, pageSize: pageSize, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetHistoryAsync(args.page, args.pageSize, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrQueueStatus> GetQueueStatusAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetQueueStatusAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetQueueStatusAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrQueueItem>> GetQueueDetailsAsync(SonarrQueueDetailsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetQueueDetailsAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetQueueDetailsAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrHistoryItem>> GetHistorySinceAsync(SonarrHistorySinceQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetHistorySinceAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetHistorySinceAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrEpisode>> QueryEpisodesAsync(SonarrEpisodeQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(QueryEpisodesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreQueryEpisodesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrCommand>> GetCommandsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCommandsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCommandsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrCommand?> GetCommandAsync(int commandId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCommandAsync),
            (Client: this, commandId: commandId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCommandAsync(args.commandId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrCommand> RescanSeriesAsync(int seriesId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(RescanSeriesAsync),
            (Client: this, seriesId: seriesId, cancellationToken: cancellationToken),
            static args => args.Client.CoreRescanSeriesAsync(args.seriesId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrEpisode>> SetEpisodesMonitoredAsync(IReadOnlyList<int> episodeIds, bool monitored,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SetEpisodesMonitoredAsync),
            (Client: this, episodeIds: episodeIds, monitored: monitored, cancellationToken: cancellationToken),
            static args => args.Client.CoreSetEpisodesMonitoredAsync(args.episodeIds, args.monitored, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrPage<SonarrQueueItem>> GetQueuePageAsync(SonarrQueueQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetQueuePageAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetQueuePageAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrPage<SonarrHistoryItem>> GetHistoryPageAsync(SonarrHistoryQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetHistoryPageAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetHistoryPageAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrPage<SonarrEpisode>> GetMissingEpisodesAsync(SonarrWantedQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMissingEpisodesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMissingEpisodesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrPage<SonarrEpisode>> GetUpgradeNeededEpisodesAsync(SonarrWantedQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetUpgradeNeededEpisodesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetUpgradeNeededEpisodesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrEpisodeFile>> GetEpisodeFilesAsync(int seriesId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeFilesAsync),
            (Client: this, seriesId: seriesId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeFilesAsync(args.seriesId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SonarrEpisodeFile?> GetEpisodeFileAsync(int id,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeFileAsync),
            (Client: this, id: id, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeFileAsync(args.id, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SonarrEpisodeFile>> GetEpisodeFilesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeFilesByIdsAsync),
            (Client: this, ids: ids, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeFilesByIdsAsync(args.ids, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<SonarrQueueItem> EnumerateQueueAsync(SonarrQueueQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateQueueAsync), CoreEnumerateQueueAsync(query, maxPages, cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<SonarrHistoryItem> EnumerateHistoryAsync(SonarrHistoryQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateHistoryAsync), CoreEnumerateHistoryAsync(query, maxPages, cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<SonarrEpisode> EnumerateMissingEpisodesAsync(SonarrWantedQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateMissingEpisodesAsync), CoreEnumerateMissingEpisodesAsync(query, maxPages, cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<SonarrEpisode> EnumerateUpgradeNeededEpisodesAsync(SonarrWantedQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateUpgradeNeededEpisodesAsync), CoreEnumerateUpgradeNeededEpisodesAsync(query, maxPages, cancellationToken), cancellationToken);
}
