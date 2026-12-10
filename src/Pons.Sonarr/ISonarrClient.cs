namespace Pons.Sonarr;

/// <summary>Read-only operations supported by the Sonarr API client.</summary>
public interface ISonarrClient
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

    /// <summary>Reads Queue from the server.</summary>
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
}
