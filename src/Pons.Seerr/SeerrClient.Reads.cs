using Pons.Http;

namespace Pons.Seerr;

public sealed partial class SeerrClient
{
    /// <inheritdoc />
    private Task<SeerrSystemStatus> CoreGetSystemStatusAsync(bool? checkUpdateAvailable = null, CancellationToken cancellationToken = default) =>
        ReadAsync<SeerrSystemStatus>(HttpApiUri.WithQuery("status", [new("checkUpdateAvailable", Flag(checkUpdateAvailable))]), cancellationToken);

    /// <inheritdoc />
    private Task<SeerrCatalogPage> CoreSearchAsync(string query, SeerrCatalogQuery? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);
        OptionalText(query, nameof(query));
        options ??= new SeerrCatalogQuery();
        var values = Catalog(options.Page, options.Language, nameof(options));
        values.Insert(0, new("query", query));
        return ReadAsync<SeerrCatalogPage>(HttpApiUri.WithQuery("search", [.. values]), cancellationToken);
    }

    /// <inheritdoc />
    private Task<SeerrCatalogPage> CoreDiscoverMoviesAsync(SeerrCatalogQuery? query = null, CancellationToken cancellationToken = default) =>
        DiscoverAsync("discover/movies", query, cancellationToken);

    /// <inheritdoc />
    private Task<SeerrCatalogPage> CoreDiscoverTvAsync(SeerrCatalogQuery? query = null, CancellationToken cancellationToken = default) =>
        DiscoverAsync("discover/tv", query, cancellationToken);

    /// <inheritdoc />
    private Task<SeerrCatalogPage> CoreGetTrendingAsync(SeerrTrendingQuery? query = null, CancellationToken cancellationToken = default)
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
    private Task<SeerrMovieDetails?> CoreGetMovieAsync(int tmdbId, string? language = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tmdbId);
        OptionalText(language, nameof(language));
        return ReadSingleAsync<SeerrMovieDetails>(HttpApiUri.WithQuery($"movie/{Number(tmdbId)}", [new("language", language)]), cancellationToken);
    }

    /// <inheritdoc />
    private Task<SeerrTvDetails?> CoreGetTvAsync(int tmdbId, string? language = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tmdbId);
        OptionalText(language, nameof(language));
        return ReadSingleAsync<SeerrTvDetails>(HttpApiUri.WithQuery($"tv/{Number(tmdbId)}", [new("language", language)]), cancellationToken);
    }

    /// <inheritdoc />
    private Task<SeerrSeason?> CoreGetSeasonAsync(int tmdbId, int seasonNumber, string? language = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tmdbId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        OptionalText(language, nameof(language));
        return ReadSingleAsync<SeerrSeason>(HttpApiUri.WithQuery($"tv/{Number(tmdbId)}/season/{Number(seasonNumber)}", [new("language", language)]), cancellationToken);
    }

    /// <inheritdoc />
    private Task<SeerrPage<SeerrMediaRequest>> CoreGetRequestsAsync(SeerrRequestQuery? query = null, CancellationToken cancellationToken = default)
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
    private Task<SeerrRequestCounts> CoreGetRequestCountsAsync(CancellationToken cancellationToken = default) =>
        ReadAsync<SeerrRequestCounts>("request/count", cancellationToken);

    /// <inheritdoc />
    private Task<SeerrMediaRequest?> CoreGetRequestAsync(int requestId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(requestId);
        return ReadSingleAsync<SeerrMediaRequest>($"request/{Number(requestId)}", cancellationToken);
    }

    /// <inheritdoc />
    private Task<SeerrPage<SeerrMediaInfo>> CoreGetMediaAsync(SeerrMediaQuery? query = null, CancellationToken cancellationToken = default)
    {
        query ??= new SeerrMediaQuery();
        var values = Paging(query.Take, query.Skip, nameof(query));
        Choice(query.Filter, nameof(query), "all", "available", "partial", "allavailable", "processing", "pending", "deleted");
        Choice(query.Sort, nameof(query), "added", "modified", "mediaAdded");
        values.AddRange([new("filter", query.Filter), new("sort", query.Sort)]);
        return ReadAsync<SeerrPage<SeerrMediaInfo>>(HttpApiUri.WithQuery("media", [.. values]), cancellationToken);
    }

    /// <inheritdoc />
    private Task<SeerrPage<SeerrUser>> CoreGetUsersAsync(SeerrUserQuery? query = null, CancellationToken cancellationToken = default)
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
    private Task<SeerrUser?> CoreGetUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
        return ReadSingleAsync<SeerrUser>($"user/{Number(userId)}", cancellationToken);
    }

    /// <inheritdoc />
    private Task<SeerrUserQuota> CoreGetUserQuotaAsync(int userId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
        return ReadAsync<SeerrUserQuota>($"user/{Number(userId)}/quota", cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<SeerrServiceServer>> CoreGetRadarrServersAsync(CancellationToken cancellationToken = default) =>
        ReadAsync<IReadOnlyList<SeerrServiceServer>>("service/radarr", cancellationToken);

    /// <inheritdoc />
    private Task<IReadOnlyList<SeerrServiceServer>> CoreGetSonarrServersAsync(CancellationToken cancellationToken = default) =>
        ReadAsync<IReadOnlyList<SeerrServiceServer>>("service/sonarr", cancellationToken);

    /// <inheritdoc />
    private Task<SeerrServiceDetails?> CoreGetRadarrServerAsync(int serverId, CancellationToken cancellationToken = default) =>
        ServiceAsync("radarr", serverId, cancellationToken);

    /// <inheritdoc />
    private Task<SeerrServiceDetails?> CoreGetSonarrServerAsync(int serverId, CancellationToken cancellationToken = default) =>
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
