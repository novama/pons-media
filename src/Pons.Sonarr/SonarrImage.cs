using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Sonarr;

/// <summary>Episode artwork returned when requested by episode or calendar reads.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrImage
{
    /// <summary>Gets the server cover type.</summary>
    public string? CoverType { get; init; }

    /// <summary>Gets the server image URL.</summary>
    public string? Url { get; init; }

    /// <summary>Gets the remote source URL.</summary>
    public string? RemoteUrl { get; init; }

    /// <summary>Gets or sets provider response fields without named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
