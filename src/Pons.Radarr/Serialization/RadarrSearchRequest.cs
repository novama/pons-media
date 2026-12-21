namespace Pons.Radarr.Serialization;

internal sealed record RadarrSearchRequest
{
    public string Name { get; } = "MoviesSearch";
    public required int[] MovieIds { get; init; }
}
