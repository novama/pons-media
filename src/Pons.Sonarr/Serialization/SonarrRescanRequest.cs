namespace Pons.Sonarr.Serialization;

internal sealed record SonarrRescanRequest
{
    public string Name { get; } = "RescanSeries";
    public required int SeriesId { get; init; }
}
