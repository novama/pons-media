using System.Globalization;
using Pons.Http;

namespace Pons.Radarr;

public sealed partial class RadarrClient
{
    /// <inheritdoc />
    private Task<IReadOnlyList<RadarrMovie>> CoreGetCalendarAsync(RadarrCalendarQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new RadarrCalendarQuery();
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
            new("tags", query.Tags.Count == 0 ? null : string.Join(',', query.Tags)),
        };
        return RequiredAsync(HttpApiUri.WithQuery("calendar", [.. parameters]),
            Metadata<IReadOnlyList<RadarrMovie>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<RadarrDiskSpace>> CoreGetDiskSpaceAsync(CancellationToken cancellationToken = default) =>
        RequiredAsync("diskspace", Metadata<IReadOnlyList<RadarrDiskSpace>>(), cancellationToken);

    /// <inheritdoc />
    private Task<IReadOnlyList<RadarrCustomFormat>> CoreGetCustomFormatsAsync(CancellationToken cancellationToken = default) =>
        RequiredAsync("customformat", Metadata<IReadOnlyList<RadarrCustomFormat>>(), cancellationToken);

    /// <inheritdoc />
    private Task<IReadOnlyList<RadarrQualityDefinition>> CoreGetQualityDefinitionsAsync(CancellationToken cancellationToken = default) =>
        RequiredAsync("qualitydefinition", Metadata<IReadOnlyList<RadarrQualityDefinition>>(), cancellationToken);

}
