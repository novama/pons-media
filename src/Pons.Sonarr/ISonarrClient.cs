namespace Pons.Sonarr;

/// <summary>Reads and explicit monitoring/rescan operations supported by the Sonarr API client.</summary>
public partial interface ISonarrClient
{
    /// <summary>Reads SystemStatus from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<SonarrSystemStatus> GetSystemStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads Health from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<SonarrHealthIssue>> GetHealthAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads QualityProfiles from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<SonarrQualityProfile>> GetQualityProfilesAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads RootFolders from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<SonarrRootFolder>> GetRootFoldersAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads Tags from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<SonarrTag>> GetTagsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads AllSeries from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<SonarrSeries>> GetAllSeriesAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads Series from the server.</summary>
    /// <param name="id">The positive resource identifier.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The resource, or null for HTTP 404.</returns>
    Task<SonarrSeries?> GetSeriesAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Reads LookupSeries from the server.</summary>
    /// <param name="term">The catalog lookup term.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<SonarrSeries>> LookupSeriesAsync(string term, CancellationToken cancellationToken = default);

    /// <summary>Reads Episodes from the server.</summary>
    /// <param name="seriesId">The positive series identifier.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<SonarrEpisode>> GetEpisodesAsync(int seriesId, CancellationToken cancellationToken = default);

    /// <summary>Reads Episode from the server.</summary>
    /// <param name="id">The positive resource identifier.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The resource, or null for HTTP 404.</returns>
    Task<SonarrEpisode?> GetEpisodeAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Reads a queue page with the server defaults, which omit downloads without a matched series.</summary>
    /// <param name="page">The page number, starting at 1.</param>
    /// <param name="pageSize">The positive number of records per page.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<SonarrPage<SonarrQueueItem>> GetQueueAsync(int page = 1, int pageSize = 50,
        CancellationToken cancellationToken = default);

    /// <summary>Reads History from the server.</summary>
    /// <param name="page">The page number, starting at 1.</param>
    /// <param name="pageSize">The positive number of records per page.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<SonarrPage<SonarrHistoryItem>> GetHistoryAsync(int page = 1, int pageSize = 50,
        CancellationToken cancellationToken = default);

    /// <summary>Reads a filtered, sorted queue page. Set IncludeUnknownSeriesItems to include unmatched downloads.</summary>
    /// <param name="query">The validated paging and service-specific filters.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<SonarrPage<SonarrQueueItem>> GetQueuePageAsync(SonarrQueueQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>Reads a filtered, sorted page of history without changing existing paging methods.</summary>
    /// <param name="query">The validated paging and service-specific filters.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<SonarrPage<SonarrHistoryItem>> GetHistoryPageAsync(SonarrHistoryQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>Reads missing media.</summary>
    /// <param name="query">Paging and monitoring filters; null uses a bounded first page.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<SonarrPage<SonarrEpisode>> GetMissingEpisodesAsync(SonarrWantedQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>Reads media below the configured quality or custom-format cutoff.</summary>
    /// <param name="query">Paging and monitoring filters; null uses a bounded first page.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<SonarrPage<SonarrEpisode>> GetUpgradeNeededEpisodesAsync(SonarrWantedQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>Reads file details for a series, including quality and audio/video metadata.</summary>
    /// <param name="seriesId">The positive series identifier.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<IReadOnlyList<SonarrEpisodeFile>> GetEpisodeFilesAsync(int seriesId,
        CancellationToken cancellationToken = default);

    /// <summary>Reads one file; HTTP 404 returns null.</summary>
    /// <param name="id">The positive file identifier.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<SonarrEpisodeFile?> GetEpisodeFileAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Reads an explicit nonempty selection of file identifiers in one request.</summary>
    /// <param name="ids">Positive file identifiers; empty selections are rejected.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<IReadOnlyList<SonarrEpisodeFile>> GetEpisodeFilesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default);

    /// <summary>Enumerates queue pages. Set IncludeUnknownSeriesItems to include unmatched downloads.</summary>
    /// <param name="query">The initial page and filters; collections must not be mutated during enumeration.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<SonarrQueueItem> EnumerateQueueAsync(SonarrQueueQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default);

    /// <summary>Lazily reads pages with cancellation and an explicit safety limit; results are not a transactional snapshot.</summary>
    /// <param name="query">The initial page and filters; collections must not be mutated during enumeration.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<SonarrHistoryItem> EnumerateHistoryAsync(SonarrHistoryQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default);

    /// <summary>Lazily reads pages with cancellation and an explicit safety limit; results are not a transactional snapshot.</summary>
    /// <param name="query">The initial page and filters; collections must not be mutated during enumeration.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<SonarrEpisode> EnumerateMissingEpisodesAsync(SonarrWantedQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default);

    /// <summary>Lazily reads pages with cancellation and an explicit safety limit; results are not a transactional snapshot.</summary>
    /// <param name="query">The initial page and filters; collections must not be mutated during enumeration.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<SonarrEpisode> EnumerateUpgradeNeededEpisodesAsync(SonarrWantedQuery? query = null,
        int maxPages = 1000,
        CancellationToken cancellationToken = default);
}
