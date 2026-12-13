namespace Pons.Bazarr;

public sealed partial class BazarrClient
{
    /// <inheritdoc />
    public Task<BazarrHistoryStatistics> GetHistoryStatisticsAsync(BazarrHistoryStatisticsQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetHistoryStatisticsAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetHistoryStatisticsAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrLanguage>> GetLanguagesAsync(bool? history = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetLanguagesAsync),
            (Client: this, history: history, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetLanguagesAsync(args.history, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrTag>> GetMovieTagsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieTagsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieTagsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrTag>> GetSeriesTagsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeriesTagsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeriesTagsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrScheduledTask>> GetScheduledTasksAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetScheduledTasksAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetScheduledTasksAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<BazarrCoordinationSettings> GetCoordinationSettingsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetCoordinationSettingsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetCoordinationSettingsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<BazarrSystemStatus> GetSystemStatusAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSystemStatusAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSystemStatusAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrHealthIssue>> GetHealthAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetHealthAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetHealthAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrJob>> GetJobsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetJobsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetJobsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrLanguageProfile>> GetLanguageProfilesAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetLanguageProfilesAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetLanguageProfilesAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrEpisode>> GetEpisodesAsync(int seriesId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodesAsync),
            (Client: this, seriesId: seriesId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodesAsync(args.seriesId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<BazarrPage<BazarrMovie>> GetMoviesAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMoviesAsync),
            (Client: this, start: start, length: length, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMoviesAsync(args.start, args.length, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<BazarrPage<BazarrSeries>> GetSeriesAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeriesAsync),
            (Client: this, start: start, length: length, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeriesAsync(args.start, args.length, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<BazarrPage<BazarrWantedMovie>> GetWantedMoviesAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetWantedMoviesAsync),
            (Client: this, start: start, length: length, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetWantedMoviesAsync(args.start, args.length, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<BazarrPage<BazarrWantedEpisode>> GetWantedEpisodesAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetWantedEpisodesAsync),
            (Client: this, start: start, length: length, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetWantedEpisodesAsync(args.start, args.length, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<BazarrPage<BazarrHistoryItem>> GetMovieHistoryAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieHistoryAsync),
            (Client: this, start: start, length: length, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieHistoryAsync(args.start, args.length, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<BazarrPage<BazarrHistoryItem>> GetEpisodeHistoryAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeHistoryAsync),
            (Client: this, start: start, length: length, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeHistoryAsync(args.start, args.length, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrMovieBlacklistItem>> GetMovieBlacklistAsync(BazarrPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieBlacklistAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieBlacklistAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrEpisodeBlacklistItem>> GetEpisodeBlacklistAsync(BazarrPageQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodeBlacklistAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodeBlacklistAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<BazarrPage<BazarrMovie>> GetMoviesPageAsync(BazarrLibraryQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMoviesPageAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMoviesPageAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<BazarrPage<BazarrSeries>> GetSeriesPageAsync(BazarrLibraryQuery query,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeriesPageAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeriesPageAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrMovie>> GetMoviesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMoviesByIdsAsync),
            (Client: this, ids: ids, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMoviesByIdsAsync(args.ids, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrSeries>> GetSeriesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeriesByIdsAsync),
            (Client: this, ids: ids, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeriesByIdsAsync(args.ids, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrEpisode>> GetEpisodesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetEpisodesByIdsAsync),
            (Client: this, ids: ids, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetEpisodesByIdsAsync(args.ids, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrProviderStatus>> GetProviderStatusAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetProviderStatusAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetProviderStatusAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<BazarrMovie> EnumerateMoviesAsync(BazarrLibraryQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateMoviesAsync), CoreEnumerateMoviesAsync(query, maxPages, cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<BazarrSeries> EnumerateSeriesAsync(BazarrLibraryQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateSeriesAsync), CoreEnumerateSeriesAsync(query, maxPages, cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<BazarrWantedMovie> EnumerateWantedMoviesAsync(BazarrPageQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateWantedMoviesAsync), CoreEnumerateWantedMoviesAsync(query, maxPages, cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<BazarrWantedEpisode> EnumerateWantedEpisodesAsync(BazarrPageQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateWantedEpisodesAsync), CoreEnumerateWantedEpisodesAsync(query, maxPages, cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<BazarrHistoryItem> EnumerateMovieHistoryAsync(BazarrPageQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateMovieHistoryAsync), CoreEnumerateMovieHistoryAsync(query, maxPages, cancellationToken), cancellationToken);

    /// <inheritdoc />
    public IAsyncEnumerable<BazarrHistoryItem> EnumerateEpisodeHistoryAsync(BazarrPageQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default) =>
        _diagnostics.ObserveEnumerable(nameof(EnumerateEpisodeHistoryAsync), CoreEnumerateEpisodeHistoryAsync(query, maxPages, cancellationToken), cancellationToken);
}
