using System.Runtime.CompilerServices;
using Pons.Http;

namespace Pons.Radarr;

public sealed partial class RadarrClient
{
    /// <inheritdoc />
    private Task<RadarrPage<RadarrQueueItem>> CoreGetQueuePageAsync(RadarrQueueQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return RequiredAsync(BuildQueuePath(query), Metadata<RadarrPage<RadarrQueueItem>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<RadarrPage<RadarrHistoryItem>> CoreGetHistoryPageAsync(RadarrHistoryQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return RequiredAsync(BuildHistoryPath(query), Metadata<RadarrPage<RadarrHistoryItem>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<RadarrPage<RadarrMovie>> CoreGetMissingMoviesAsync(RadarrWantedQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new RadarrWantedQuery();
        var values = PageParameters(query.Page, query.PageSize, query.SortKey, query.SortDescending, nameof(query));
        values.Add(new("monitored", Flag(query.Monitored)));
        return RequiredAsync(HttpApiUri.WithQuery("wanted/missing", [.. values]),
            Metadata<RadarrPage<RadarrMovie>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<RadarrPage<RadarrMovie>> CoreGetUpgradeNeededMoviesAsync(RadarrWantedQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new RadarrWantedQuery();
        var values = PageParameters(query.Page, query.PageSize, query.SortKey, query.SortDescending, nameof(query));
        values.Add(new("monitored", Flag(query.Monitored)));
        return RequiredAsync(HttpApiUri.WithQuery("wanted/cutoff", [.. values]),
            Metadata<RadarrPage<RadarrMovie>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<RadarrMovieFile>> CoreGetMovieFilesAsync(int movieId,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        return RequiredAsync(HttpApiUri.WithQuery("moviefile", [new("movieId", Number(movieId))]),
            Metadata<IReadOnlyList<RadarrMovieFile>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<RadarrMovieFile?> CoreGetMovieFileAsync(int id, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return GetAsync($"moviefile/{Number(id)}", Metadata<RadarrMovieFile>(), true, cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<RadarrMovieFile>> CoreGetMovieFilesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ids);
        if (ids.Count == 0)
        {
            throw new ArgumentException("Provide at least one file identifier.", nameof(ids));
        }
        var values = new List<KeyValuePair<string, string?>>();
        AddIds(values, "movieFileIds", ids, nameof(ids));
        return RequiredAsync(HttpApiUri.WithQuery("moviefile", [.. values]),
            Metadata<IReadOnlyList<RadarrMovieFile>>(), cancellationToken);
    }

    /// <inheritdoc />
    private IAsyncEnumerable<RadarrQueueItem> CoreEnumerateQueueAsync(RadarrQueueQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new RadarrQueueQuery();
        _ = BuildQueuePath(query);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
        var initial = query;
        return EnumeratePagesAsync((page, size, token) => CoreGetQueuePageAsync(initial with
        {
            Page = page,
            PageSize = size,
        }, token), query.Page, query.PageSize, maxPages, cancellationToken);
    }

    /// <inheritdoc />
    private IAsyncEnumerable<RadarrHistoryItem> CoreEnumerateHistoryAsync(RadarrHistoryQuery? query = null,
        int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new RadarrHistoryQuery();
        _ = BuildHistoryPath(query);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
        var initial = query;
        return EnumeratePagesAsync((page, size, token) => CoreGetHistoryPageAsync(initial with
        {
            Page = page,
            PageSize = size,
        }, token), query.Page, query.PageSize, maxPages, cancellationToken);
    }

    /// <inheritdoc />
    private IAsyncEnumerable<RadarrMovie> CoreEnumerateMissingMoviesAsync(RadarrWantedQuery? query = null,
        int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new RadarrWantedQuery();
        _ = PageParameters(query.Page, query.PageSize, query.SortKey, query.SortDescending, nameof(query));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
        var initial = query;
        return EnumeratePagesAsync((page, size, token) => CoreGetMissingMoviesAsync(initial with
        {
            Page = page,
            PageSize = size,
        }, token), query.Page, query.PageSize, maxPages, cancellationToken);
    }

    /// <inheritdoc />
    private IAsyncEnumerable<RadarrMovie> CoreEnumerateUpgradeNeededMoviesAsync(RadarrWantedQuery? query = null,
        int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new RadarrWantedQuery();
        _ = PageParameters(query.Page, query.PageSize, query.SortKey, query.SortDescending, nameof(query));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
        var initial = query;
        return EnumeratePagesAsync((page, size, token) => CoreGetUpgradeNeededMoviesAsync(initial with
        {
            Page = page,
            PageSize = size,
        }, token), query.Page, query.PageSize, maxPages, cancellationToken);
    }

    private static string BuildQueuePath(RadarrQueueQuery query)
    {
        var values = PageParameters(query.Page, query.PageSize, query.SortKey, query.SortDescending, nameof(query));
        AddIds(values, "movieIds", query.MovieIds, nameof(query));
        foreach (var status in query.Statuses)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                throw new ArgumentException("Queue statuses cannot be blank.", nameof(query));
            }
            values.Add(new("status", status));
        }
        values.Add(new("protocol", query.Protocol));
        values.Add(new("includeMovie", Flag(query.IncludeMovie)));
        values.Add(new("includeUnknownMovieItems", Flag(query.IncludeUnknownMovieItems)));
        return HttpApiUri.WithQuery("queue", [.. values]);
    }

    private static string BuildHistoryPath(RadarrHistoryQuery query)
    {
        var values = PageParameters(query.Page, query.PageSize, query.SortKey, query.SortDescending, nameof(query));
        AddIds(values, "movieIds", query.MovieIds, nameof(query));
        foreach (var code in query.EventTypes)
        {
            if (code < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(query), "Event codes cannot be negative.");
            }
            values.Add(new("eventType", Number(code)));
        }
        values.Add(new("downloadId", query.DownloadId));
        values.Add(new("includeMovie", Flag(query.IncludeMovie)));
        return HttpApiUri.WithQuery("history", [.. values]);
    }

    private static List<KeyValuePair<string, string?>> PageParameters(int page, int pageSize, string sortKey,
        bool descending, string argumentName)
    {
        if (page <= 0 || pageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(argumentName, "Page and PageSize must be positive.");
        }
        if (string.IsNullOrWhiteSpace(sortKey))
        {
            throw new ArgumentException("SortKey cannot be blank.", argumentName);
        }
        return [new("page", Number(page)), new("pageSize", Number(pageSize)), new("sortKey", sortKey),
            new("sortDirection", descending ? "descending" : "ascending")];
    }

    private static void AddIds(List<KeyValuePair<string, string?>> values, string key, IReadOnlyList<int> ids,
        string argumentName)
    {
        foreach (var id in ids)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(argumentName, "Identifiers must be positive.");
            }
            values.Add(new(key, Number(id)));
        }
    }

    private static string? Flag(bool? value) => value is { } flag ? flag ? "true" : "false" : null;

    private static async IAsyncEnumerable<T> EnumeratePagesAsync<T>(
        Func<int, int, CancellationToken, Task<RadarrPage<T>>> fetch, int page, int size, int maxPages,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        for (var fetched = 0; ; fetched++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var result = await fetch(page, size, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            if (result.Records.Count == 0)
            {
                yield break;
            }
            if (result.Page != page || result.PageSize <= 0 || result.Records.Count > result.PageSize ||
                result.TotalRecords < 0)
            {
                throw new RadarrException("Radarr returned inconsistent paging metadata.");
            }
            foreach (var item in result.Records)
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return item;
            }
            var consumed = ((long)page - 1) * result.PageSize + result.Records.Count;
            if (consumed >= result.TotalRecords)
            {
                yield break;
            }
            if (fetched >= maxPages - 1 || page == int.MaxValue)
            {
                throw new RadarrException("The pagination limit was reached before the server reported completion.");
            }
            page++;
            size = result.PageSize;
        }
    }
}
