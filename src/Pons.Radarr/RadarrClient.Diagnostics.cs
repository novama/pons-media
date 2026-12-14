using System.Globalization;
using Pons.Http;

namespace Pons.Radarr;

public sealed partial class RadarrClient
{
    /// <inheritdoc />
    private Task<RadarrQueueStatus> CoreGetQueueStatusAsync(CancellationToken cancellationToken = default) =>
        RequiredAsync("queue/status", Metadata<RadarrQueueStatus>(), cancellationToken);

    /// <inheritdoc />
    private Task<IReadOnlyList<RadarrQueueItem>> CoreGetQueueDetailsAsync(RadarrQueueDetailsQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new RadarrQueueDetailsQuery();
        var parameters = new List<KeyValuePair<string, string?>>();
        if (query.MovieId is { } id)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(query));
        }
        parameters.Add(new("movieId", query.MovieId?.ToString(CultureInfo.InvariantCulture)));
        parameters.Add(new("includeMovie", Flag(query.IncludeMovie)));
        return RequiredAsync(HttpApiUri.WithQuery("queue/details", [.. parameters]),
            Metadata<IReadOnlyList<RadarrQueueItem>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<RadarrHistoryItem>> CoreGetHistorySinceAsync(RadarrHistorySinceQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (query.EventType is { } eventType)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(eventType, nameof(query));
        }
        return RequiredAsync(HttpApiUri.WithQuery("history/since",
            [new("date", query.Date.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture)),
             new("eventType", query.EventType?.ToString(CultureInfo.InvariantCulture)),
             new("includeMovie", Flag(query.IncludeMovie))]),
            Metadata<IReadOnlyList<RadarrHistoryItem>>(), cancellationToken);
    }
}
