using System.Globalization;
using Pons.Http;

namespace Pons.Sonarr;

public sealed partial class SonarrClient
{
    /// <inheritdoc />
    private Task<IReadOnlyList<SonarrEpisode>> CoreGetCalendarAsync(SonarrCalendarQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new SonarrCalendarQuery();
        if (query.Start is { } start && query.End is { } end && end < start)
        {
            throw new ArgumentException("Calendar End must not precede Start.", nameof(query));
        }

        foreach (var tag in query.Tags)
        {
            if (string.IsNullOrWhiteSpace(tag) || tag.Contains(',', StringComparison.Ordinal))
            {
                throw new ArgumentException("Calendar tags must be nonempty and cannot contain commas.", nameof(query));
            }
        }

        var parameters = new List<KeyValuePair<string, string?>>
        {
            new("start", query.Start?.ToString("O", CultureInfo.InvariantCulture)),
            new("end", query.End?.ToString("O", CultureInfo.InvariantCulture)),
            new("unmonitored", Flag(query.IncludeUnmonitored)),
            new("includeSeries", Flag(query.IncludeSeries)),
            new("includeEpisodeFile", Flag(query.IncludeEpisodeFile)),
            new("includeEpisodeImages", Flag(query.IncludeEpisodeImages)),
            new("tags", query.Tags.Count == 0 ? null : string.Join(',', query.Tags)),
        };
        return RequiredAsync(HttpApiUri.WithQuery("calendar", [.. parameters]),
            Metadata<IReadOnlyList<SonarrEpisode>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<SonarrDiskSpace>> CoreGetDiskSpaceAsync(CancellationToken cancellationToken = default) =>
        RequiredAsync("diskspace", Metadata<IReadOnlyList<SonarrDiskSpace>>(), cancellationToken);

    /// <inheritdoc />
    private Task<IReadOnlyList<SonarrCustomFormat>> CoreGetCustomFormatsAsync(CancellationToken cancellationToken = default) =>
        RequiredAsync("customformat", Metadata<IReadOnlyList<SonarrCustomFormat>>(), cancellationToken);

    /// <inheritdoc />
    private Task<IReadOnlyList<SonarrQualityDefinition>> CoreGetQualityDefinitionsAsync(CancellationToken cancellationToken = default) =>
        RequiredAsync("qualitydefinition", Metadata<IReadOnlyList<SonarrQualityDefinition>>(), cancellationToken);

}
