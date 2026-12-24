namespace Pons.Sonarr.Tests;

public sealed class InterfaceCompatibilityTests
{
    [Fact]
    public async Task ExistingImplementation_CanOmitRecoveryOperations()
    {
        ISonarrClient client = new ExistingImplementation();
        var token = TestContext.Current.CancellationToken;

        await Should.ThrowAsync<NotSupportedException>(() => client.GetSeriesByTvdbIdAsync(1, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.MarkHistoryItemFailedAsync(1, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.GrabReleaseAsync("release", 1, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.RemoveBlocklistItemAsync(1, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.RemoveQueueItemAsync(1,
            new SonarrQueueRemoval { Download = SonarrQueueDownloadAction.LeaveInClient }, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.SetSeriesMonitoredAsync(1, true, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.SearchEpisodeReleasesAsync(1, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.SearchEpisodesAsync([1], token));
        await Should.ThrowAsync<NotSupportedException>(() => client.SearchSeasonAsync(1, 0, token));
    }

    // Only implements the interface contract that existed before this batch.
    private sealed class ExistingImplementation : ISonarrClient
    {
        public Task<IReadOnlyList<SonarrEpisode>> GetCalendarAsync(SonarrCalendarQuery? query = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrDiskSpace>> GetDiskSpaceAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrCustomFormat>> GetCustomFormatsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrQualityDefinition>> GetQualityDefinitionsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<SonarrSystemStatus> GetSystemStatusAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrHealthIssue>> GetHealthAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrQualityProfile>> GetQualityProfilesAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrRootFolder>> GetRootFoldersAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrTag>> GetTagsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrSeries>> GetAllSeriesAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<SonarrSeries?> GetSeriesAsync(int id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrSeries>> LookupSeriesAsync(string term, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrEpisode>> GetEpisodesAsync(int seriesId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<SonarrEpisode?> GetEpisodeAsync(int id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<SonarrPage<SonarrQueueItem>> GetQueueAsync(int page = 1, int pageSize = 50, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<SonarrPage<SonarrHistoryItem>> GetHistoryAsync(int page = 1, int pageSize = 50, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<SonarrPage<SonarrQueueItem>> GetQueuePageAsync(SonarrQueueQuery query, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<SonarrPage<SonarrHistoryItem>> GetHistoryPageAsync(SonarrHistoryQuery query, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<SonarrPage<SonarrEpisode>> GetMissingEpisodesAsync(SonarrWantedQuery? query = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<SonarrPage<SonarrEpisode>> GetUpgradeNeededEpisodesAsync(SonarrWantedQuery? query = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrEpisodeFile>> GetEpisodeFilesAsync(int seriesId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<SonarrEpisodeFile?> GetEpisodeFileAsync(int id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrEpisodeFile>> GetEpisodeFilesByIdsAsync(IReadOnlyList<int> ids, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<SonarrQueueItem> EnumerateQueueAsync(SonarrQueueQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<SonarrHistoryItem> EnumerateHistoryAsync(SonarrHistoryQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<SonarrEpisode> EnumerateMissingEpisodesAsync(SonarrWantedQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<SonarrEpisode> EnumerateUpgradeNeededEpisodesAsync(SonarrWantedQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<SonarrQueueStatus> GetQueueStatusAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrQueueItem>> GetQueueDetailsAsync(SonarrQueueDetailsQuery? query = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrHistoryItem>> GetHistorySinceAsync(SonarrHistorySinceQuery query, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrEpisode>> QueryEpisodesAsync(SonarrEpisodeQuery query, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrCommand>> GetCommandsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<SonarrCommand?> GetCommandAsync(int commandId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<SonarrCommand> RescanSeriesAsync(int seriesId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<SonarrEpisode>> SetEpisodesMonitoredAsync(IReadOnlyList<int> episodeIds, bool monitored, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task CancelQueuedCommandAsync(int commandId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }
}
