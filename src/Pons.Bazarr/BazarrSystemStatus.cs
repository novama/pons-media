using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A SystemStatus response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrSystemStatus
{
    /// <summary>Gets the BazarrVersion value reported by Bazarr.</summary>
    [JsonPropertyName("bazarr_version")]
    public string? BazarrVersion { get; init; }

    /// <summary>Gets the SonarrVersion value reported by Bazarr.</summary>
    [JsonPropertyName("sonarr_version")]
    public string? SonarrVersion { get; init; }

    /// <summary>Gets the RadarrVersion value reported by Bazarr.</summary>
    [JsonPropertyName("radarr_version")]
    public string? RadarrVersion { get; init; }

    /// <summary>Gets the OperatingSystem value reported by Bazarr.</summary>
    [JsonPropertyName("operating_system")]
    public string? OperatingSystem { get; init; }

    /// <summary>Gets the PythonVersion value reported by Bazarr.</summary>
    [JsonPropertyName("python_version")]
    public string? PythonVersion { get; init; }

    /// <summary>Gets the DatabaseEngine value reported by Bazarr.</summary>
    [JsonPropertyName("database_engine")]
    public string? DatabaseEngine { get; init; }

    /// <summary>Gets the Timezone value reported by Bazarr.</summary>
    public string? Timezone { get; init; }

    /// <summary>Gets the CpuCores value reported by Bazarr.</summary>
    [JsonPropertyName("cpu_cores")]
    public int? CpuCores { get; init; }
}
