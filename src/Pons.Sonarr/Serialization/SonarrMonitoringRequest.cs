namespace Pons.Sonarr.Serialization;

internal sealed record SonarrMonitoringRequest
{
    public required IReadOnlyList<int> EpisodeIds { get; init; }
    public required bool Monitored { get; init; }
}
