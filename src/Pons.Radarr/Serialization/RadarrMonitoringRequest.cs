namespace Pons.Radarr.Serialization;

internal sealed record RadarrMonitoringRequest
{
    public required IReadOnlyList<int> MovieIds { get; init; }
    public required bool Monitored { get; init; }
}
