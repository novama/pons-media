namespace Pons.Bazarr.Serialization;

internal sealed record BazarrCoordinationWire
{
    public BazarrGeneralCoordinationWire? General { get; init; }
    public BazarrMediaCoordinationWire? Radarr { get; init; }
    public BazarrMediaCoordinationWire? Sonarr { get; init; }
}
