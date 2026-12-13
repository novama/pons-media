namespace Pons.Seerr;

/// <summary>Seerr catalog, availability, request and background-job management operations.</summary>
/// <remarks>Implementations support concurrent calls. Mutations are explicit and may trigger server actions.</remarks>
public partial interface ISeerrClient
{
    /// <summary>Reads server status with optional upstream update checking.</summary>
    /// <param name="checkUpdateAvailable">Optional upstream update check; null retains the server setting.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrSystemStatus> GetSystemStatusAsync(bool? checkUpdateAvailable = null, CancellationToken cancellationToken = default);

    /// <summary>Searches movie, TV and person catalogs.</summary>
    /// <param name="query">The search text or typed query parameters.</param>
    /// <param name="options">Optional page and language parameters.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrCatalogPage> SearchAsync(string query, SeerrCatalogQuery? options = null, CancellationToken cancellationToken = default);

    /// <summary>Reads the movie discovery page using page and language parameters.</summary>
    /// <param name="query">The search text or typed query parameters.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrCatalogPage> DiscoverMoviesAsync(SeerrCatalogQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads the TV discovery page using page and language parameters.</summary>
    /// <param name="query">The search text or typed query parameters.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrCatalogPage> DiscoverTvAsync(SeerrCatalogQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads trending media.</summary>
    /// <param name="query">The search text or typed query parameters.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrCatalogPage> GetTrendingAsync(SeerrTrendingQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads movie details by TMDb ID; HTTP 404 returns null.</summary>
    /// <remarks>
    ///     Seerr v3.5.2 answers HTTP 500 ("Unable to retrieve movie."), not 404, when TMDb has no
    ///     movie with this ID, and for any other failure to read it from TMDb. The method then
    ///     throws <see cref="SeerrException" /> with <see cref="SeerrException.StatusCode" /> 500,
    ///     after the default pipeline's GET retries, instead of returning null. The response does not
    ///     tell an unknown ID from a TMDb outage.
    /// </remarks>
    /// <param name="tmdbId">A positive TMDb identifier.</param>
    /// <param name="language">Optional nonblank catalog language.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrMovieDetails?> GetMovieAsync(int tmdbId, string? language = null, CancellationToken cancellationToken = default);

    /// <summary>Reads TV details by TMDb ID; HTTP 404 returns null.</summary>
    /// <remarks>
    ///     Seerr v3.5.2 answers HTTP 500 ("Unable to retrieve series."), not 404, when TMDb has no
    ///     series with this ID, and for any other failure to read it from TMDb. The method then
    ///     throws <see cref="SeerrException" /> with <see cref="SeerrException.StatusCode" /> 500,
    ///     after the default pipeline's GET retries, instead of returning null. The response does not
    ///     tell an unknown ID from a TMDb outage.
    /// </remarks>
    /// <param name="tmdbId">A positive TMDb identifier.</param>
    /// <param name="language">Optional nonblank catalog language.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrTvDetails?> GetTvAsync(int tmdbId, string? language = null, CancellationToken cancellationToken = default);

    /// <summary>Reads a TV season, including season zero for specials; HTTP 404 returns null.</summary>
    /// <remarks>
    ///     Seerr v3.5.2 answers HTTP 500 ("Unable to retrieve season."), not 404, when TMDb does not
    ///     know this series or season, and for any other failure to read it from TMDb. The method then
    ///     throws <see cref="SeerrException" /> with <see cref="SeerrException.StatusCode" /> 500,
    ///     after the default pipeline's GET retries, instead of returning null. The response does not
    ///     tell an unknown ID from a TMDb outage.
    /// </remarks>
    /// <param name="tmdbId">A positive TMDb identifier.</param>
    /// <param name="seasonNumber">A nonnegative season number; zero selects specials.</param>
    /// <param name="language">Optional nonblank catalog language.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrSeason?> GetSeasonAsync(int tmdbId, int seasonNumber, string? language = null, CancellationToken cancellationToken = default);

    /// <summary>Reads a bounded page of requests.</summary>
    /// <param name="query">The search text or typed query parameters.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrPage<SeerrMediaRequest>> GetRequestsAsync(SeerrRequestQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads aggregate request counts.</summary>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrRequestCounts> GetRequestCountsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads a Seerr request by request ID; HTTP 404 returns null.</summary>
    /// <param name="requestId">A positive Seerr request identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrMediaRequest?> GetRequestAsync(int requestId, CancellationToken cancellationToken = default);

    /// <summary>Reads a bounded page of media availability records.</summary>
    /// <param name="query">The search text or typed query parameters.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrPage<SeerrMediaInfo>> GetMediaAsync(SeerrMediaQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads a bounded page of users.</summary>
    /// <param name="query">The search text or typed query parameters.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrPage<SeerrUser>> GetUsersAsync(SeerrUserQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads one Seerr user; HTTP 404 returns null.</summary>
    /// <param name="userId">A positive Seerr user identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrUser?> GetUserAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>Reads a user quota without creating a request.</summary>
    /// <param name="userId">A positive Seerr user identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrUserQuota> GetUserQuotaAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>Reads sanitized Radarr server summaries.</summary>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<IReadOnlyList<SeerrServiceServer>> GetRadarrServersAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads sanitized Sonarr server summaries.</summary>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<IReadOnlyList<SeerrServiceServer>> GetSonarrServersAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads Radarr profiles, folders and tags; zero is a valid server ID. HTTP 404 returns null.</summary>
    /// <param name="serverId">A nonnegative Seerr service identifier; zero is valid.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrServiceDetails?> GetRadarrServerAsync(int serverId, CancellationToken cancellationToken = default);

    /// <summary>Reads Sonarr profiles, folders, languages and tags; zero is a valid server ID. HTTP 404 returns null.</summary>
    /// <param name="serverId">A nonnegative Seerr service identifier; zero is valid.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrServiceDetails?> GetSonarrServerAsync(int serverId, CancellationToken cancellationToken = default);

    /// <summary>Explicitly creates a request; server approval rules may immediately trigger a download.</summary>
    /// <param name="request">Explicit request fields; TV seasons must be selected.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrMediaRequest> CreateRequestAsync(SeerrCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>Explicitly edits a pending request; server permissions and transition rules apply.</summary>
    /// <param name="requestId">A positive Seerr request identifier.</param>
    /// <param name="request">Explicit request fields; TV seasons must be selected.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrMediaRequest> UpdateRequestAsync(int requestId, SeerrUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>Explicitly deletes a request; this does not directly delete media files.</summary>
    /// <param name="requestId">A positive Seerr request identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>Completion of the explicit operation.</returns>
    Task DeleteRequestAsync(int requestId, CancellationToken cancellationToken = default);

    /// <summary>Explicitly approves a request and may trigger a download.</summary>
    /// <param name="requestId">A positive Seerr request identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrMediaRequest> ApproveRequestAsync(int requestId, CancellationToken cancellationToken = default);

    /// <summary>Explicitly declines a request.</summary>
    /// <param name="requestId">A positive Seerr request identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrMediaRequest> DeclineRequestAsync(int requestId, CancellationToken cancellationToken = default);

    /// <summary>Explicitly retries a failed request and may trigger a download.</summary>
    /// <param name="requestId">A positive Seerr request identifier.</param>
    /// <param name="cancellationToken">Cancels the request and body read; cancellation does not undo a server action.</param>
    /// <returns>The provider response described by this operation.</returns>
    Task<SeerrMediaRequest> RetryRequestAsync(int requestId, CancellationToken cancellationToken = default);
}
