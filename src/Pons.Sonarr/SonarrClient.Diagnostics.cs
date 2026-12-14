using System.Globalization;
using Pons.Http;

namespace Pons.Sonarr;

public sealed partial class SonarrClient
{
    /// <inheritdoc />
    private Task<SonarrQueueStatus> CoreGetQueueStatusAsync(CancellationToken cancellationToken = default) =>
        RequiredAsync("queue/status", Metadata<SonarrQueueStatus>(), cancellationToken);

    /// <inheritdoc />
    private Task<IReadOnlyList<SonarrQueueItem>> CoreGetQueueDetailsAsync(SonarrQueueDetailsQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new SonarrQueueDetailsQuery();
        var parameters = new List<KeyValuePair<string, string?>>();
        if (query.SeriesId is { } id)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(query));
            if (query.EpisodeIds.Count > 0)
            {
                throw new ArgumentException("Choose a series filter or episode identifiers, not both.", nameof(query));
            }
        }
        parameters.Add(new("seriesId", query.SeriesId?.ToString(CultureInfo.InvariantCulture)));
        AddIds(parameters, "episodeIds", query.EpisodeIds, nameof(query));
        parameters.Add(new("includeSeries", Flag(query.IncludeSeries)));
        parameters.Add(new("includeEpisode", Flag(query.IncludeEpisode)));
        return RequiredAsync(HttpApiUri.WithQuery("queue/details", [.. parameters]),
            Metadata<IReadOnlyList<SonarrQueueItem>>(), cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<SonarrHistoryItem>> CoreGetHistorySinceAsync(SonarrHistorySinceQuery query,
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
             new("includeSeries", Flag(query.IncludeSeries)), new("includeEpisode", Flag(query.IncludeEpisode))]),
            Metadata<IReadOnlyList<SonarrHistoryItem>>(), cancellationToken);
    }
}
