using System.Text.Json.Serialization;

namespace Pons.Bazarr.Serialization;

internal sealed record BazarrMediaCoordinationWire
{
    [JsonPropertyName("only_monitored")]
    public bool? OnlyMonitored { get; init; }

    [JsonPropertyName("sync_only_monitored_movies")]
    public bool? SyncOnlyMonitoredMovies { get; init; }

    [JsonPropertyName("sync_only_monitored_series")]
    public bool? SyncOnlyMonitoredSeries { get; init; }

    [JsonPropertyName("sync_only_monitored_episodes")]
    public bool? SyncOnlyMonitoredEpisodes { get; init; }
}
