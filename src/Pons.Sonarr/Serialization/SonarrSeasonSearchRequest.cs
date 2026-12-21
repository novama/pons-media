namespace Pons.Sonarr.Serialization;

internal sealed record SonarrSeasonSearchRequest
{
    public string Name { get; } = "SeasonSearch";
    public required int SeriesId { get; init; }
    public required int SeasonNumber { get; init; }
}
