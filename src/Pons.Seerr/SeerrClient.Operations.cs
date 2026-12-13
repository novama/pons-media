namespace Pons.Seerr;

public sealed partial class SeerrClient
{
    /// <inheritdoc />
    public Task<IReadOnlyList<SeerrJob>> GetJobsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetJobsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetJobsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrJob> RunJobAsync(string jobId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(RunJobAsync),
            (Client: this, jobId: jobId, cancellationToken: cancellationToken),
            static args => args.Client.CoreRunJobAsync(args.jobId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrJob> CancelJobAsync(string jobId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(CancelJobAsync),
            (Client: this, jobId: jobId, cancellationToken: cancellationToken),
            static args => args.Client.CoreCancelJobAsync(args.jobId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrSystemStatus> GetSystemStatusAsync(bool? checkUpdateAvailable = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSystemStatusAsync),
            (Client: this, checkUpdateAvailable: checkUpdateAvailable, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSystemStatusAsync(args.checkUpdateAvailable, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrCatalogPage> SearchAsync(string query, SeerrCatalogQuery? options = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SearchAsync),
            (Client: this, query: query, options: options, cancellationToken: cancellationToken),
            static args => args.Client.CoreSearchAsync(args.query, args.options, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrCatalogPage> DiscoverMoviesAsync(SeerrCatalogQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(DiscoverMoviesAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreDiscoverMoviesAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrCatalogPage> DiscoverTvAsync(SeerrCatalogQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(DiscoverTvAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreDiscoverTvAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrCatalogPage> GetTrendingAsync(SeerrTrendingQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTrendingAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTrendingAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrMovieDetails?> GetMovieAsync(int tmdbId, string? language = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMovieAsync),
            (Client: this, tmdbId: tmdbId, language: language, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMovieAsync(args.tmdbId, args.language, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrTvDetails?> GetTvAsync(int tmdbId, string? language = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetTvAsync),
            (Client: this, tmdbId: tmdbId, language: language, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetTvAsync(args.tmdbId, args.language, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrSeason?> GetSeasonAsync(int tmdbId, int seasonNumber, string? language = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSeasonAsync),
            (Client: this, tmdbId: tmdbId, seasonNumber: seasonNumber, language: language, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSeasonAsync(args.tmdbId, args.seasonNumber, args.language, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrPage<SeerrMediaRequest>> GetRequestsAsync(SeerrRequestQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetRequestsAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetRequestsAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrRequestCounts> GetRequestCountsAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetRequestCountsAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetRequestCountsAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrMediaRequest?> GetRequestAsync(int requestId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetRequestAsync),
            (Client: this, requestId: requestId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetRequestAsync(args.requestId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrPage<SeerrMediaInfo>> GetMediaAsync(SeerrMediaQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetMediaAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetMediaAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrPage<SeerrUser>> GetUsersAsync(SeerrUserQuery? query = null,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetUsersAsync),
            (Client: this, query: query, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetUsersAsync(args.query, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrUser?> GetUserAsync(int userId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetUserAsync),
            (Client: this, userId: userId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetUserAsync(args.userId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrUserQuota> GetUserQuotaAsync(int userId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetUserQuotaAsync),
            (Client: this, userId: userId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetUserQuotaAsync(args.userId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SeerrServiceServer>> GetRadarrServersAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetRadarrServersAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetRadarrServersAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SeerrServiceServer>> GetSonarrServersAsync(CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSonarrServersAsync),
            (Client: this, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSonarrServersAsync(args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrServiceDetails?> GetRadarrServerAsync(int serverId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetRadarrServerAsync),
            (Client: this, serverId: serverId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetRadarrServerAsync(args.serverId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrServiceDetails?> GetSonarrServerAsync(int serverId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(GetSonarrServerAsync),
            (Client: this, serverId: serverId, cancellationToken: cancellationToken),
            static args => args.Client.CoreGetSonarrServerAsync(args.serverId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrMediaRequest> CreateRequestAsync(SeerrCreateRequest request,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(CreateRequestAsync),
            (Client: this, request: request, cancellationToken: cancellationToken),
            static args => args.Client.CoreCreateRequestAsync(args.request, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrMediaRequest> UpdateRequestAsync(int requestId, SeerrUpdateRequest request,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(UpdateRequestAsync),
            (Client: this, requestId: requestId, request: request, cancellationToken: cancellationToken),
            static args => args.Client.CoreUpdateRequestAsync(args.requestId, args.request, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task DeleteRequestAsync(int requestId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(DeleteRequestAsync),
            (Client: this, requestId: requestId, cancellationToken: cancellationToken),
            static args => args.Client.CoreDeleteRequestAsync(args.requestId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrMediaRequest> ApproveRequestAsync(int requestId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(ApproveRequestAsync),
            (Client: this, requestId: requestId, cancellationToken: cancellationToken),
            static args => args.Client.CoreApproveRequestAsync(args.requestId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrMediaRequest> DeclineRequestAsync(int requestId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(DeclineRequestAsync),
            (Client: this, requestId: requestId, cancellationToken: cancellationToken),
            static args => args.Client.CoreDeclineRequestAsync(args.requestId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrMediaRequest> RetryRequestAsync(int requestId,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(RetryRequestAsync),
            (Client: this, requestId: requestId, cancellationToken: cancellationToken),
            static args => args.Client.CoreRetryRequestAsync(args.requestId, args.cancellationToken), cancellationToken);
}
