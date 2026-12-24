namespace Pons.Bazarr.Tests;

public sealed class InterfaceCompatibilityTests
{
    [Fact]
    public async Task ExistingImplementation_CanOmitSyncOperations()
    {
        IBazarrClient client = new ExistingImplementation();
        var token = TestContext.Current.CancellationToken;
        await Should.ThrowAsync<NotSupportedException>(() => client.SyncMovieAsync(1, token));
        await Should.ThrowAsync<NotSupportedException>(() => client.SyncSeriesAsync(1, token));
    }

    private sealed class ExistingImplementation : IBazarrClient
    {
        public Task<BazarrHistoryStatistics> GetHistoryStatisticsAsync(BazarrHistoryStatisticsQuery? query = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrLanguage>> GetLanguagesAsync(bool? history = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrTag>> GetMovieTagsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrTag>> GetSeriesTagsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<BazarrCoordinationSettings> GetCoordinationSettingsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrScheduledTask>> GetScheduledTasksAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<BazarrSystemStatus> GetSystemStatusAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrHealthIssue>> GetHealthAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrJob>> GetJobsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrLanguageProfile>> GetLanguageProfilesAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrEpisode>> GetEpisodesAsync(int seriesId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<BazarrPage<BazarrMovie>> GetMoviesAsync(int start = 0, int length = 50, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<BazarrPage<BazarrSeries>> GetSeriesAsync(int start = 0, int length = 50, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<BazarrPage<BazarrWantedMovie>> GetWantedMoviesAsync(int start = 0, int length = 50, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<BazarrPage<BazarrWantedEpisode>> GetWantedEpisodesAsync(int start = 0, int length = 50, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<BazarrPage<BazarrHistoryItem>> GetMovieHistoryAsync(int start = 0, int length = 50, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<BazarrPage<BazarrHistoryItem>> GetEpisodeHistoryAsync(int start = 0, int length = 50, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<BazarrPage<BazarrMovie>> GetMoviesPageAsync(BazarrLibraryQuery query, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<BazarrPage<BazarrSeries>> GetSeriesPageAsync(BazarrLibraryQuery query, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrMovie>> GetMoviesByIdsAsync(IReadOnlyList<int> ids, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrSeries>> GetSeriesByIdsAsync(IReadOnlyList<int> ids, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrEpisode>> GetEpisodesByIdsAsync(IReadOnlyList<int> ids, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrProviderStatus>> GetProviderStatusAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<BazarrMovie> EnumerateMoviesAsync(BazarrLibraryQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<BazarrSeries> EnumerateSeriesAsync(BazarrLibraryQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<BazarrWantedMovie> EnumerateWantedMoviesAsync(BazarrPageQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<BazarrWantedEpisode> EnumerateWantedEpisodesAsync(BazarrPageQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<BazarrHistoryItem> EnumerateMovieHistoryAsync(BazarrPageQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public IAsyncEnumerable<BazarrHistoryItem> EnumerateEpisodeHistoryAsync(BazarrPageQuery? query = null, int maxPages = 1000, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrMovieBlacklistItem>> GetMovieBlacklistAsync(BazarrPageQuery? query = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<BazarrEpisodeBlacklistItem>> GetEpisodeBlacklistAsync(BazarrPageQuery? query = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }
}
