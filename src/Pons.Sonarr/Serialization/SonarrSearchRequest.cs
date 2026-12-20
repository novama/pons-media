namespace Pons.Sonarr.Serialization;

internal sealed record SonarrSearchRequest
{
    public string Name { get; } = "EpisodeSearch";
    public required int[] EpisodeIds { get; init; }
}
