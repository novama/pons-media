namespace Pons.Radarr;

/// <summary>Read-only operations supported by the Radarr API client.</summary>
public interface IRadarrClient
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

    /// <summary>Reads Queue from the server.</summary>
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
}
