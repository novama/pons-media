using System.Globalization;
using System.Runtime.CompilerServices;
using Pons.Http;

namespace Pons.Bazarr;

public sealed partial class BazarrClient
{
    /// <inheritdoc />
    private Task<BazarrPage<BazarrMovie>> CoreGetMoviesPageAsync(BazarrLibraryQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return RequiredAsync(BuildLibraryPath("movies", query), Metadata<BazarrPage<BazarrMovie>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<BazarrPage<BazarrSeries>> CoreGetSeriesPageAsync(BazarrLibraryQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return RequiredAsync(BuildLibraryPath("series", query), Metadata<BazarrPage<BazarrSeries>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<BazarrMovie>> CoreGetMoviesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default)
    {
        var values = SelectionParameters("radarrid[]", ids);
        values.Add(new("start", "0"));
        values.Add(new("length", Number(ids.Count)));
        return ReadMovieSelectionAsync(HttpApiUri.WithQuery("movies", [.. values]), cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<BazarrSeries>> CoreGetSeriesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default)
    {
        var values = SelectionParameters("seriesid[]", ids);
        values.Add(new("start", "0"));
        values.Add(new("length", Number(ids.Count)));
        return ReadSeriesSelectionAsync(HttpApiUri.WithQuery("series", [.. values]), cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<BazarrEpisode>> CoreGetEpisodesByIdsAsync(IReadOnlyList<int> ids,
        CancellationToken cancellationToken = default)
    {
        var values = SelectionParameters("episodeid[]", ids);
        return ReadEnvelopeAsync<IReadOnlyList<BazarrEpisode>>(HttpApiUri.WithQuery("episodes", [.. values]), cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<BazarrProviderStatus>> CoreGetProviderStatusAsync(CancellationToken cancellationToken = default)
    {
        return ReadEnvelopeAsync<IReadOnlyList<BazarrProviderStatus>>("providers", cancellationToken);
    }

    /// <inheritdoc />
    private IAsyncEnumerable<BazarrMovie> CoreEnumerateMoviesAsync(BazarrLibraryQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new BazarrLibraryQuery();
        _ = BuildLibraryPath("movies", query);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
        var initial = query;
        return EnumeratePagesAsync((start, token) => CoreGetMoviesPageAsync(initial with { Start = start }, token),
            query.Start, query.Length, maxPages, cancellationToken);
    }

    /// <inheritdoc />
    private IAsyncEnumerable<BazarrSeries> CoreEnumerateSeriesAsync(BazarrLibraryQuery? query = null, int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new BazarrLibraryQuery();
        _ = BuildLibraryPath("series", query);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
        var initial = query;
        return EnumeratePagesAsync((start, token) => CoreGetSeriesPageAsync(initial with { Start = start }, token),
            query.Start, query.Length, maxPages, cancellationToken);
    }

    /// <inheritdoc />
    private IAsyncEnumerable<BazarrWantedMovie> CoreEnumerateWantedMoviesAsync(BazarrPageQuery? query = null,
        int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new BazarrPageQuery();
        ValidatePage(query.Start, query.Length, nameof(query));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
        var initial = query;
        return EnumeratePagesAsync((start, token) => CoreGetWantedMoviesAsync(start, initial.Length, token),
            query.Start, query.Length, maxPages, cancellationToken);
    }

    /// <inheritdoc />
    private IAsyncEnumerable<BazarrWantedEpisode> CoreEnumerateWantedEpisodesAsync(BazarrPageQuery? query = null,
        int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new BazarrPageQuery();
        ValidatePage(query.Start, query.Length, nameof(query));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
        var initial = query;
        return EnumeratePagesAsync((start, token) => CoreGetWantedEpisodesAsync(start, initial.Length, token),
            query.Start, query.Length, maxPages, cancellationToken);
    }

    /// <inheritdoc />
    private IAsyncEnumerable<BazarrHistoryItem> CoreEnumerateMovieHistoryAsync(BazarrPageQuery? query = null,
        int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new BazarrPageQuery();
        ValidatePage(query.Start, query.Length, nameof(query));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
        var initial = query;
        return EnumeratePagesAsync((start, token) => CoreGetMovieHistoryAsync(start, initial.Length, token),
            query.Start, query.Length, maxPages, cancellationToken);
    }

    /// <inheritdoc />
    private IAsyncEnumerable<BazarrHistoryItem> CoreEnumerateEpisodeHistoryAsync(BazarrPageQuery? query = null,
        int maxPages = 1000,
        CancellationToken cancellationToken = default)
    {
        query ??= new BazarrPageQuery();
        ValidatePage(query.Start, query.Length, nameof(query));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
        var initial = query;
        return EnumeratePagesAsync((start, token) => CoreGetEpisodeHistoryAsync(start, initial.Length, token),
            query.Start, query.Length, maxPages, cancellationToken);
    }

    private async Task<IReadOnlyList<BazarrMovie>> ReadMovieSelectionAsync(string path, CancellationToken token) =>
        (await RequiredAsync(path, Metadata<BazarrPage<BazarrMovie>>(), token).ConfigureAwait(false)).Data;

    private async Task<IReadOnlyList<BazarrSeries>> ReadSeriesSelectionAsync(string path, CancellationToken token) =>
        (await RequiredAsync(path, Metadata<BazarrPage<BazarrSeries>>(), token).ConfigureAwait(false)).Data;

    private static string BuildLibraryPath(string path, BazarrLibraryQuery query)
    {
        ValidatePage(query.Start, query.Length, nameof(query));
        if (string.IsNullOrWhiteSpace(query.SortBy))
        {
            throw new ArgumentException("SortBy cannot be blank.", nameof(query));
        }
        if (query.LanguageProfileId <= 0 || (query.WithoutLanguageProfile && query.LanguageProfileId.HasValue))
        {
            throw new ArgumentException("Use a positive profile identifier or WithoutLanguageProfile, not both.",
                nameof(query));
        }
        var values = new List<KeyValuePair<string, string?>>
        {
            new("start", Number(query.Start)), new("length", Number(query.Length)),
            new("sort_by", query.SortBy), new("sort_order", query.SortDescending ? "desc" : "asc"),
            new("monitored", Flag(query.Monitored)), new("missing", Flag(query.MissingSubtitles)),
            new("profileid", query.WithoutLanguageProfile ? "none" : query.LanguageProfileId?.ToString(
                CultureInfo.InvariantCulture)), new("audio_language", query.AudioLanguage),
        };
        foreach (var tag in query.Tags)
        {
            if (string.IsNullOrWhiteSpace(tag))
            {
                throw new ArgumentException("Tags cannot be blank.", nameof(query));
            }
            values.Add(new("tags[]", tag));
        }
        return HttpApiUri.WithQuery(path, [.. values]);
    }

    private static List<KeyValuePair<string, string?>> SelectionParameters(string key, IReadOnlyList<int> ids)
    {
        ArgumentNullException.ThrowIfNull(ids);
        if (ids.Count == 0)
        {
            throw new ArgumentException("Provide at least one identifier.", nameof(ids));
        }
        var values = new List<KeyValuePair<string, string?>>();
        foreach (var id in ids)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(ids), "Identifiers must be positive.");
            }
            values.Add(new(key, Number(id)));
        }
        return values;
    }

    private static void ValidatePage(int start, int length, string argumentName)
    {
        if (start < 0 || length <= 0)
        {
            throw new ArgumentOutOfRangeException(argumentName, "Start must be nonnegative and Length positive.");
        }
    }

    private static string? Flag(bool? value) => value is { } flag ? flag ? "true" : "false" : null;

    private static async IAsyncEnumerable<T> EnumeratePagesAsync<T>(
        Func<int, CancellationToken, Task<BazarrPage<T>>> fetch, int start, int length, int maxPages,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        for (var fetched = 0; ; fetched++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var result = await fetch(start, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            if (result.Data.Count == 0)
            {
                yield break;
            }
            if (result.Total < 0 || result.Data.Count > length)
            {
                throw new BazarrException("Bazarr returned inconsistent paging metadata.");
            }
            foreach (var item in result.Data)
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return item;
            }
            var next = (long)start + result.Data.Count;
            if (next >= result.Total)
            {
                yield break;
            }
            if (fetched >= maxPages - 1 || next > int.MaxValue)
            {
                throw new BazarrException("The pagination limit was reached before the server reported completion.");
            }
            start = (int)next;
        }
    }
}
