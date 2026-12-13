namespace Pons.Radarr.Serialization;

internal sealed record RadarrRescanRequest
{
    public string Name { get; } = "RescanMovie";
    public required int MovieId { get; init; }
}
