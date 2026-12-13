using System.Text.Json.Serialization;

namespace Pons.Bazarr.Serialization;

internal sealed record BazarrGeneralCoordinationWire
{
    [JsonPropertyName("use_radarr")]
    public bool? UseRadarr { get; init; }

    [JsonPropertyName("use_sonarr")]
    public bool? UseSonarr { get; init; }
}
