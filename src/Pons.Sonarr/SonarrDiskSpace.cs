using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Sonarr;

/// <summary>Storage capacity reported by the server, in bytes.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrDiskSpace
{
    /// <summary>Gets the resource identifier when supplied.</summary>
    public int Id { get; init; }

    /// <summary>Gets the mounted filesystem path.</summary>
    public string? Path { get; init; }

    /// <summary>Gets the filesystem label.</summary>
    public string? Label { get; init; }

    /// <summary>Gets available bytes.</summary>
    public long FreeSpace { get; init; }

    /// <summary>Gets total bytes.</summary>
    public long TotalSpace { get; init; }

    /// <summary>Gets or sets provider response fields without named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
