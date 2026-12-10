namespace Pons.Bazarr;

/// <summary>Read-only operations supported by the Bazarr API client.</summary>
public interface IBazarrClient
{
    /// <summary>Reads SystemStatus from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<BazarrSystemStatus> GetSystemStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads Health from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<BazarrHealthIssue>> GetHealthAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads Jobs from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<BazarrJob>> GetJobsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads LanguageProfiles from the server.</summary>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<BazarrLanguageProfile>> GetLanguageProfilesAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads Episodes from the server.</summary>
    /// <param name="seriesId">The positive series identifier.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<IReadOnlyList<BazarrEpisode>> GetEpisodesAsync(int seriesId, CancellationToken cancellationToken = default);

    /// <summary>Reads Movies from the server.</summary>
    /// <param name="start">The zero-based paging offset.</param>
    /// <param name="length">The positive number of records per page.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<BazarrPage<BazarrMovie>> GetMoviesAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default);

    /// <summary>Reads Series from the server.</summary>
    /// <param name="start">The zero-based paging offset.</param>
    /// <param name="length">The positive number of records per page.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<BazarrPage<BazarrSeries>> GetSeriesAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default);

    /// <summary>Reads WantedMovies from the server.</summary>
    /// <param name="start">The zero-based paging offset.</param>
    /// <param name="length">The positive number of records per page.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<BazarrPage<BazarrWantedMovie>> GetWantedMoviesAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default);

    /// <summary>Reads WantedEpisodes from the server.</summary>
    /// <param name="start">The zero-based paging offset.</param>
    /// <param name="length">The positive number of records per page.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<BazarrPage<BazarrWantedEpisode>> GetWantedEpisodesAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default);

    /// <summary>Reads MovieHistory from the server.</summary>
    /// <param name="start">The zero-based paging offset.</param>
    /// <param name="length">The positive number of records per page.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<BazarrPage<BazarrHistoryItem>> GetMovieHistoryAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default);

    /// <summary>Reads EpisodeHistory from the server.</summary>
    /// <param name="start">The zero-based paging offset.</param>
    /// <param name="length">The positive number of records per page.</param>
    /// <param name="cancellationToken">Cancels the request and response-body read.</param>
    /// <returns>The server response. Request subsequent pages explicitly.</returns>
    Task<BazarrPage<BazarrHistoryItem>> GetEpisodeHistoryAsync(int start = 0, int length = 50,
        CancellationToken cancellationToken = default);
}
