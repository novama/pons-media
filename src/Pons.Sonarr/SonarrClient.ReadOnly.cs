using System.Globalization;
using System.Runtime.CompilerServices;
using Pons.Http;

namespace Pons.Sonarr;

public sealed partial class SonarrClient
{
    /// <inheritdoc />
    private Task<SonarrPage<SonarrQueueItem>> CoreGetQueuePageAsync(SonarrQueueQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return RequiredAsync(BuildQueuePath(query), Metadata<SonarrPage<SonarrQueueItem>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<SonarrPage<SonarrHistoryItem>> CoreGetHistoryPageAsync(SonarrHistoryQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return RequiredAsync(BuildHistoryPath(query), Metadata<SonarrPage<SonarrHistoryItem>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<SonarrPage<SonarrEpisode>> CoreGetMissingEpisodesAsync(SonarrWantedQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new SonarrWantedQuery();
        var values = PageParameters(query.Page, query.PageSize, query.SortKey, query.SortDescending, nameof(query));
        values.Add(new("monitored", Flag(query.Monitored)));
        values.Add(new("includeSeries", Flag(query.IncludeSeries)));
        return RequiredAsync(HttpApiUri.WithQuery("wanted/missing", [.. values]),
            Metadata<SonarrPage<SonarrEpisode>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<SonarrPage<SonarrEpisode>> CoreGetUpgradeNeededEpisodesAsync(SonarrWantedQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new SonarrWantedQuery();
        var values = PageParameters(query.Page, query.PageSize, query.SortKey, query.SortDescending, nameof(query));
        values.Add(new("monitored", Flag(query.Monitored)));
        values.Add(new("includeSeries", Flag(query.IncludeSeries)));
        values.Add(new("includeEpisodeFile", "true"));
        return RequiredAsync(HttpApiUri.WithQuery("wanted/cutoff", [.. values]),
            Metadata<SonarrPage<SonarrEpisode>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<SonarrEpisodeFile>> CoreGetEpisodeFilesAsync(int seriesId,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        return RequiredAsync(HttpApiUri.WithQuery("episodefile", [new("seriesId", Number(seriesId))]),
            Metadata<IReadOnlyList<SonarrEpisodeFile>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<SonarrEpisodeFile?> CoreGetEpisodeFileAsync(int id, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return GetAsync($"episodefile/{Number(id)}", Metadata<SonarrEpisodeFile>(), true, cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<SonarrEpisodeFile>> CoreGetEpisodeFilesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ids);
        if (ids.Count == 0)
        {
            throw new ArgumentException("Provide at least one file identifier.", nameof(ids));
        }
        var values = new List<KeyValuePair<string, string?>>();
        AddIds(values, "episodeFileIds", ids, nameof(ids));
        return RequiredAsync(HttpApiUri.WithQuery("episodefile", [.. values]),
            Metadata<IReadOnlyList<SonarrEpisodeFile>>(), cancellationToken);
    }

    /// <inheritdoc />
    private IAsyncEnumerable<SonarrQueueItem> CoreEnumerateQueueAsync(SonarrQueueQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new SonarrQueueQuery();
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
    private IAsyncEnumerable<SonarrHistoryItem> CoreEnumerateHistoryAsync(SonarrHistoryQuery? query = null,
        int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new SonarrHistoryQuery();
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
    private IAsyncEnumerable<SonarrEpisode> CoreEnumerateMissingEpisodesAsync(SonarrWantedQuery? query = null,
        int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new SonarrWantedQuery();
        _ = PageParameters(query.Page, query.PageSize, query.SortKey, query.SortDescending, nameof(query));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
        var initial = query;
        return EnumeratePagesAsync((page, size, token) => CoreGetMissingEpisodesAsync(initial with
        {
            Page = page,
            PageSize = size,
        }, token), query.Page, query.PageSize, maxPages, cancellationToken);
    }

    /// <inheritdoc />
    private IAsyncEnumerable<SonarrEpisode> CoreEnumerateUpgradeNeededEpisodesAsync(SonarrWantedQuery? query = null,
        int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new SonarrWantedQuery();
        _ = PageParameters(query.Page, query.PageSize, query.SortKey, query.SortDescending, nameof(query));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
        var initial = query;
        return EnumeratePagesAsync((page, size, token) => CoreGetUpgradeNeededEpisodesAsync(initial with
        {
            Page = page,
            PageSize = size,
        }, token), query.Page, query.PageSize, maxPages, cancellationToken);
    }

    private static string BuildQueuePath(SonarrQueueQuery query)
    {
        var values = PageParameters(query.Page, query.PageSize, query.SortKey, query.SortDescending, nameof(query));
        AddIds(values, "seriesIds", query.SeriesIds, nameof(query));
        foreach (var status in query.Statuses)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                throw new ArgumentException("Queue statuses cannot be blank.", nameof(query));
            }
            values.Add(new("status", status));
        }
        values.Add(new("protocol", query.Protocol));
        values.Add(new("includeSeries", Flag(query.IncludeSeries)));
        values.Add(new("includeUnknownSeriesItems", Flag(query.IncludeUnknownSeriesItems)));
        values.Add(new("includeEpisode", Flag(query.IncludeEpisode)));
        return HttpApiUri.WithQuery("queue", [.. values]);
    }

    private static string BuildHistoryPath(SonarrHistoryQuery query)
    {
        var values = PageParameters(query.Page, query.PageSize, query.SortKey, query.SortDescending, nameof(query));
        AddIds(values, "seriesIds", query.SeriesIds, nameof(query));
        foreach (var code in query.EventTypes)
        {
            if (code < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(query), "Event codes cannot be negative.");
            }
            values.Add(new("eventType", Number(code)));
        }
        values.Add(new("downloadId", query.DownloadId));
        values.Add(new("includeSeries", Flag(query.IncludeSeries)));
        if (query.EpisodeId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(query), "EpisodeId must be positive when provided.");
        }
        values.Add(new("episodeId", query.EpisodeId?.ToString(CultureInfo.InvariantCulture)));
        values.Add(new("includeEpisode", Flag(query.IncludeEpisode)));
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
        Func<int, int, CancellationToken, Task<SonarrPage<T>>> fetch, int page, int size, int maxPages,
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
                throw new SonarrException("Sonarr returned inconsistent paging metadata.");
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
                throw new SonarrException("The pagination limit was reached before the server reported completion.");
            }
            page++;
            size = result.PageSize;
        }
    }
}
