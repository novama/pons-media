using Pons.Http;

namespace Pons.Seerr;

public sealed partial class SeerrClient
{
    /// <inheritdoc />
    public Task<SeerrSystemStatus> GetSystemStatusAsync(bool? checkUpdateAvailable = null, CancellationToken cancellationToken = default) =>
        ReadAsync<SeerrSystemStatus>(HttpApiUri.WithQuery("status", [new("checkUpdateAvailable", Flag(checkUpdateAvailable))]), cancellationToken);

    /// <inheritdoc />
    public Task<SeerrCatalogPage> SearchAsync(string query, SeerrCatalogQuery? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);
        OptionalText(query, nameof(query));
        options ??= new SeerrCatalogQuery();
        var values = Catalog(options.Page, options.Language, nameof(options));
        values.Insert(0, new("query", query));
        return ReadAsync<SeerrCatalogPage>(HttpApiUri.WithQuery("search", [.. values]), cancellationToken);
    }

    /// <inheritdoc />
    public Task<SeerrCatalogPage> DiscoverMoviesAsync(SeerrCatalogQuery? query = null, CancellationToken cancellationToken = default) =>
        DiscoverAsync("discover/movies", query, cancellationToken);

    /// <inheritdoc />
    public Task<SeerrCatalogPage> DiscoverTvAsync(SeerrCatalogQuery? query = null, CancellationToken cancellationToken = default) =>
        DiscoverAsync("discover/tv", query, cancellationToken);

    /// <inheritdoc />
    public Task<SeerrCatalogPage> GetTrendingAsync(SeerrTrendingQuery? query = null, CancellationToken cancellationToken = default)
    {
        query ??= new SeerrTrendingQuery();
        Choice(query.MediaType, nameof(query), "all", "movie", "tv");
        Choice(query.TimeWindow, nameof(query), "day", "week");
        var values = Catalog(query.Page, query.Language, nameof(query));
        values.Add(new("mediaType", query.MediaType));
        values.Add(new("timeWindow", query.TimeWindow));
        return ReadAsync<SeerrCatalogPage>(HttpApiUri.WithQuery("discover/trending", [.. values]), cancellationToken);
    }

    /// <inheritdoc />
    public Task<SeerrMovieDetails?> GetMovieAsync(int tmdbId, string? language = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tmdbId);
        OptionalText(language, nameof(language));
        return ReadSingleAsync<SeerrMovieDetails>(HttpApiUri.WithQuery($"movie/{Number(tmdbId)}", [new("language", language)]), cancellationToken);
    }

    /// <inheritdoc />
    public Task<SeerrTvDetails?> GetTvAsync(int tmdbId, string? language = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tmdbId);
        OptionalText(language, nameof(language));
        return ReadSingleAsync<SeerrTvDetails>(HttpApiUri.WithQuery($"tv/{Number(tmdbId)}", [new("language", language)]), cancellationToken);
    }

    /// <inheritdoc />
    public Task<SeerrSeason?> GetSeasonAsync(int tmdbId, int seasonNumber, string? language = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tmdbId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        OptionalText(language, nameof(language));
        return ReadSingleAsync<SeerrSeason>(HttpApiUri.WithQuery($"tv/{Number(tmdbId)}/season/{Number(seasonNumber)}", [new("language", language)]), cancellationToken);
    }

    /// <inheritdoc />
    public Task<SeerrPage<SeerrMediaRequest>> GetRequestsAsync(SeerrRequestQuery? query = null, CancellationToken cancellationToken = default)
    {
        query ??= new SeerrRequestQuery();
        var values = Paging(query.Take, query.Skip, nameof(query));
        Choice(query.Filter, nameof(query), "all", "approved", "available", "pending", "processing", "unavailable", "failed", "deleted", "completed");
        Choice(query.Sort, nameof(query), "added", "modified");
        Choice(query.SortDirection, nameof(query), "asc", "desc");
        Choice(query.MediaType, nameof(query), "movie", "tv", "all");
        if (query.RequestedBy is { } userId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId, nameof(query));
        }
        values.AddRange([new("filter", query.Filter), new("sort", query.Sort), new("sortDirection", query.SortDirection),
            new("requestedBy", Number(query.RequestedBy)), new("mediaType", query.MediaType)]);
        return ReadAsync<SeerrPage<SeerrMediaRequest>>(HttpApiUri.WithQuery("request", [.. values]), cancellationToken);
    }

    /// <inheritdoc />
    public Task<SeerrRequestCounts> GetRequestCountsAsync(CancellationToken cancellationToken = default) =>
        ReadAsync<SeerrRequestCounts>("request/count", cancellationToken);

    /// <inheritdoc />
    public Task<SeerrMediaRequest?> GetRequestAsync(int requestId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(requestId);
        return ReadSingleAsync<SeerrMediaRequest>($"request/{Number(requestId)}", cancellationToken);
    }

    /// <inheritdoc />
    public Task<SeerrPage<SeerrMediaInfo>> GetMediaAsync(SeerrMediaQuery? query = null, CancellationToken cancellationToken = default)
    {
        query ??= new SeerrMediaQuery();
        var values = Paging(query.Take, query.Skip, nameof(query));
        Choice(query.Filter, nameof(query), "all", "available", "partial", "allavailable", "processing", "pending", "deleted");
        Choice(query.Sort, nameof(query), "added", "modified", "mediaAdded");
        values.AddRange([new("filter", query.Filter), new("sort", query.Sort)]);
        return ReadAsync<SeerrPage<SeerrMediaInfo>>(HttpApiUri.WithQuery("media", [.. values]), cancellationToken);
    }

    /// <inheritdoc />
    public Task<SeerrPage<SeerrUser>> GetUsersAsync(SeerrUserQuery? query = null, CancellationToken cancellationToken = default)
    {
        query ??= new SeerrUserQuery();
        var values = Paging(query.Take, query.Skip, nameof(query));
        Choice(query.Sort, nameof(query), "created", "updated", "requests", "displayname", "usertype", "role");
        Choice(query.SortDirection, nameof(query), "asc", "desc");
        OptionalText(query.Search, nameof(query));
        values.AddRange([new("sort", query.Sort), new("sortDirection", query.SortDirection), new("q", query.Search)]);
        return ReadAsync<SeerrPage<SeerrUser>>(HttpApiUri.WithQuery("user", [.. values]), cancellationToken);
    }

    /// <inheritdoc />
    public Task<SeerrUser?> GetUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
        return ReadSingleAsync<SeerrUser>($"user/{Number(userId)}", cancellationToken);
    }

    /// <inheritdoc />
    public Task<SeerrUserQuota> GetUserQuotaAsync(int userId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
        return ReadAsync<SeerrUserQuota>($"user/{Number(userId)}/quota", cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<SeerrServiceServer>> GetRadarrServersAsync(CancellationToken cancellationToken = default) =>
        ReadAsync<IReadOnlyList<SeerrServiceServer>>("service/radarr", cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<SeerrServiceServer>> GetSonarrServersAsync(CancellationToken cancellationToken = default) =>
        ReadAsync<IReadOnlyList<SeerrServiceServer>>("service/sonarr", cancellationToken);

    /// <inheritdoc />
    public Task<SeerrServiceDetails?> GetRadarrServerAsync(int serverId, CancellationToken cancellationToken = default) =>
        ServiceAsync("radarr", serverId, cancellationToken);

    /// <inheritdoc />
    public Task<SeerrServiceDetails?> GetSonarrServerAsync(int serverId, CancellationToken cancellationToken = default) =>
        ServiceAsync("sonarr", serverId, cancellationToken);

    private Task<SeerrCatalogPage> DiscoverAsync(string path, SeerrCatalogQuery? query, CancellationToken token)
    {
        query ??= new SeerrCatalogQuery();
        return ReadAsync<SeerrCatalogPage>(HttpApiUri.WithQuery(path, [.. Catalog(query.Page, query.Language, nameof(query))]), token);
    }

    private Task<SeerrServiceDetails?> ServiceAsync(string service, int serverId, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(serverId);
        return ReadSingleAsync<SeerrServiceDetails>($"service/{service}/{Number(serverId)}", token);
    }
}
