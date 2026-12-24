namespace Pons.Radarr.Tests;

public sealed class InterfaceCompatibilityTests
{
    [Fact]
    public async Task ExistingImplementation_CanOmitRecoveryOperations()
    {
        IRadarrClient client = new ExistingImplementation();
        var token = TestContext.Current.CancellationToken;

        await Should.ThrowAsync<NotSupportedException>(() => client.GetMoviesByTmdbIdAsync(1, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.MarkHistoryItemFailedAsync(1, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.GrabReleaseAsync("release", 1, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.RemoveBlocklistItemAsync(1, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.RemoveQueueItemAsync(1,
            new RadarrQueueRemoval { Download = RadarrQueueDownloadAction.LeaveInClient }, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.SearchReleasesAsync(1, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.SearchMoviesAsync([1], token));
    }

    // Only implements the interface contract that existed before this batch.
    private sealed class ExistingImplementation : IRadarrClient
    {
        public Task<IReadOnlyList<RadarrMovie>> GetCalendarAsync(RadarrCalendarQuery? query = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrDiskSpace>> GetDiskSpaceAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrCustomFormat>> GetCustomFormatsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrQualityDefinition>> GetQualityDefinitionsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrCollectionDetails>> GetCollectionsAsync(int? tmdbId = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrCollectionDetails?> GetCollectionAsync(int id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrSystemStatus> GetSystemStatusAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrHealthIssue>> GetHealthAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrQualityProfile>> GetQualityProfilesAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrRootFolder>> GetRootFoldersAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrTag>> GetTagsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrMovie>> GetMoviesAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrMovie?> GetMovieAsync(int id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrMovie>> LookupMoviesAsync(string term, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrPage<RadarrQueueItem>> GetQueueAsync(int page = 1, int pageSize = 50, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrPage<RadarrHistoryItem>> GetHistoryAsync(int page = 1, int pageSize = 50, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrPage<RadarrQueueItem>> GetQueuePageAsync(RadarrQueueQuery query, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrPage<RadarrHistoryItem>> GetHistoryPageAsync(RadarrHistoryQuery query, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrPage<RadarrMovie>> GetMissingMoviesAsync(RadarrWantedQuery? query = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrPage<RadarrMovie>> GetUpgradeNeededMoviesAsync(RadarrWantedQuery? query = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrMovieFile>> GetMovieFilesAsync(int movieId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrMovieFile?> GetMovieFileAsync(int id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrMovieFile>> GetMovieFilesByIdsAsync(IReadOnlyList<int> ids, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<RadarrQueueItem> EnumerateQueueAsync(RadarrQueueQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<RadarrHistoryItem> EnumerateHistoryAsync(RadarrHistoryQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<RadarrMovie> EnumerateMissingMoviesAsync(RadarrWantedQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<RadarrMovie> EnumerateUpgradeNeededMoviesAsync(RadarrWantedQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrQueueStatus> GetQueueStatusAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrQueueItem>> GetQueueDetailsAsync(RadarrQueueDetailsQuery? query = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrHistoryItem>> GetHistorySinceAsync(RadarrHistorySinceQuery query, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrCommand>> GetCommandsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrCommand?> GetCommandAsync(int commandId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrCommand> RescanMovieAsync(int movieId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<RadarrMovie> SetMovieMonitoredAsync(int movieId, bool monitored, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<RadarrMovie>> SetMoviesMonitoredAsync(IReadOnlyList<int> movieIds, bool monitored, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task CancelQueuedCommandAsync(int commandId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }
}
