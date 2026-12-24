namespace Pons.Bazarr;

/// <summary>Reads and explicit synchronization supported by the Bazarr API client.</summary>
public partial interface IBazarrClient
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

    /// <summary>Reads a filtered and sorted page without changing the existing paging method.</summary>
    /// <param name="query">The validated offset, length and library filters.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<BazarrPage<BazarrMovie>> GetMoviesPageAsync(BazarrLibraryQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>Reads a filtered and sorted page without changing the existing paging method.</summary>
    /// <param name="query">The validated offset, length and library filters.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<BazarrPage<BazarrSeries>> GetSeriesPageAsync(BazarrLibraryQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>Reads a nonempty selection of identifiers using the server bulk filter.</summary>
    /// <param name="ids">Positive Radarr movie identifiers; empty is rejected.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<IReadOnlyList<BazarrMovie>> GetMoviesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default);

    /// <summary>Reads a nonempty selection of identifiers using the server bulk filter.</summary>
    /// <param name="ids">Positive Sonarr series identifiers; empty is rejected.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<IReadOnlyList<BazarrSeries>> GetSeriesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default);

    /// <summary>Reads a nonempty selection of identifiers using the server bulk filter.</summary>
    /// <param name="ids">Positive Sonarr episode identifiers; empty is rejected.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<IReadOnlyList<BazarrEpisode>> GetEpisodesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default);

    /// <summary>Reads provider status and server-formatted retry information.</summary>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    Task<IReadOnlyList<BazarrProviderStatus>> GetProviderStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>Lazily reads offset pages with cancellation and a safety limit; results are not a transactional snapshot.</summary>
    /// <param name="query">The starting offset and page settings; do not mutate supplied collections while enumerating.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<BazarrMovie> EnumerateMoviesAsync(BazarrLibraryQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default);

    /// <summary>Lazily reads offset pages with cancellation and a safety limit; results are not a transactional snapshot.</summary>
    /// <param name="query">The starting offset and page settings; do not mutate supplied collections while enumerating.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<BazarrSeries> EnumerateSeriesAsync(BazarrLibraryQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default);

    /// <summary>Lazily reads offset pages with cancellation and a safety limit; results are not a transactional snapshot.</summary>
    /// <param name="query">The starting offset and page settings; do not mutate supplied collections while enumerating.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<BazarrWantedMovie> EnumerateWantedMoviesAsync(BazarrPageQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default);

    /// <summary>Lazily reads offset pages with cancellation and a safety limit; results are not a transactional snapshot.</summary>
    /// <param name="query">The starting offset and page settings; do not mutate supplied collections while enumerating.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<BazarrWantedEpisode> EnumerateWantedEpisodesAsync(BazarrPageQuery? query = null,
        int maxPages = 1000,
        CancellationToken cancellationToken = default);

    /// <summary>Lazily reads offset pages with cancellation and a safety limit; results are not a transactional snapshot.</summary>
    /// <param name="query">The starting offset and page settings; do not mutate supplied collections while enumerating.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<BazarrHistoryItem> EnumerateMovieHistoryAsync(BazarrPageQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default);

    /// <summary>Lazily reads offset pages with cancellation and a safety limit; results are not a transactional snapshot.</summary>
    /// <param name="query">The starting offset and page settings; do not mutate supplied collections while enumerating.</param>
    /// <param name="maxPages">The positive page limit; exceeding it throws rather than silently truncating.</param>
    /// <param name="cancellationToken">Cancels requests, body reads and enumeration.</param>
    /// <returns>The requested result.</returns>
    IAsyncEnumerable<BazarrHistoryItem> EnumerateEpisodeHistoryAsync(BazarrPageQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default);
}
