namespace Pons.Radarr;

/// <summary>Reads and explicit monitoring/rescan operations supported by the Radarr API client.</summary>
public partial interface IRadarrClient
{
    /// <summary>Reads SystemStatus from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<RadarrSystemStatus> GetSystemStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads Health from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<RadarrHealthIssue>> GetHealthAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads QualityProfiles from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<RadarrQualityProfile>> GetQualityProfilesAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads RootFolders from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<RadarrRootFolder>> GetRootFoldersAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads Tags from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<RadarrTag>> GetTagsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads Movies from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<RadarrMovie>> GetMoviesAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads Movie from the server.</summary>
    /// <param name="id">The positive resource identifier.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The resource, or null for HTTP 404.</returns>
    Task<RadarrMovie?> GetMovieAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Reads LookupMovies from the server.</summary>
    /// <param name="term">The catalog lookup term.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<RadarrMovie>> LookupMoviesAsync(string term, CancellationToken cancellationToken = default);

    /// <summary>Reads a queue page with the server defaults, which omit downloads without a matched movie.</summary>
    /// <param name="page">The page number, starting at 1.</param>
    /// <param name="pageSize">The positive number of records per page.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<RadarrPage<RadarrQueueItem>> GetQueueAsync(int page = 1, int pageSize = 50,
        CancellationToken cancellationToken = default);

    /// <summary>Reads History from the server.</summary>
    /// <param name="page">The page number, starting at 1.</param>
    /// <param name="pageSize">The positive number of records per page.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<RadarrPage<RadarrHistoryItem>> GetHistoryAsync(int page = 1, int pageSize = 50,
        CancellationToken cancellationToken = default);

    /// <summary>Reads a filtered, sorted queue page. Set IncludeUnknownMovieItems to include unmatched downloads.</summary>
    /// <param name="query">The validated paging and service-specific filters.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<RadarrPage<RadarrQueueItem>> GetQueuePageAsync(RadarrQueueQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>Reads a filtered, sorted page of history without changing existing paging methods.</summary>
    /// <param name="query">The validated paging and service-specific filters.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<RadarrPage<RadarrHistoryItem>> GetHistoryPageAsync(RadarrHistoryQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>Reads missing media.</summary>
    /// <param name="query">Paging and monitoring filters; null uses a bounded first page.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<RadarrPage<RadarrMovie>> GetMissingMoviesAsync(RadarrWantedQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>Reads media below the configured quality or custom-format cutoff.</summary>
    /// <param name="query">Paging and monitoring filters; null uses a bounded first page.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<RadarrPage<RadarrMovie>> GetUpgradeNeededMoviesAsync(RadarrWantedQuery? query = null,
        CancellationToken cancellationToken = default);

    /// <summary>Reads file details for a movie, including quality and audio/video metadata.</summary>
    /// <param name="movieId">The positive movie identifier.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<IReadOnlyList<RadarrMovieFile>> GetMovieFilesAsync(int movieId, CancellationToken cancellationToken = default);

    /// <summary>Reads one file; HTTP 404 returns null.</summary>
    /// <param name="id">The positive file identifier.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<RadarrMovieFile?> GetMovieFileAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Reads an explicit nonempty selection of file identifiers in one request.</summary>
    /// <param name="ids">Positive file identifiers; empty selections are rejected.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<IReadOnlyList<RadarrMovieFile>> GetMovieFilesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default);

    /// <summary>Enumerates queue pages. Set IncludeUnknownMovieItems to include unmatched downloads.</summary>
    /// <param name="query">The initial page and filters; collections must not be mutated during enumeration.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<RadarrQueueItem> EnumerateQueueAsync(RadarrQueueQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default);

    /// <summary>Lazily reads pages with cancellation and an explicit safety limit; results are not a transactional snapshot.</summary>
    /// <param name="query">The initial page and filters; collections must not be mutated during enumeration.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<RadarrHistoryItem> EnumerateHistoryAsync(RadarrHistoryQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default);

    /// <summary>Lazily reads pages with cancellation and an explicit safety limit; results are not a transactional snapshot.</summary>
    /// <param name="query">The initial page and filters; collections must not be mutated during enumeration.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<RadarrMovie> EnumerateMissingMoviesAsync(RadarrWantedQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default);

    /// <summary>Lazily reads pages with cancellation and an explicit safety limit; results are not a transactional snapshot.</summary>
    /// <param name="query">The initial page and filters; collections must not be mutated during enumeration.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<RadarrMovie> EnumerateUpgradeNeededMoviesAsync(RadarrWantedQuery? query = null,
        int maxPages = 1000,
        CancellationToken cancellationToken = default);
}
