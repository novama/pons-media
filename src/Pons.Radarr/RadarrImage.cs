using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Radarr;

/// <summary>Artwork metadata reported by Radarr.</summary>
/// <remarks>Treat responses as snapshots; collections are not deeply immutable.</remarks>
public sealed record RadarrImage
{
    /// <summary>Gets the server cover type, preserving future values.</summary>
    public string? CoverType { get; init; }

    /// <summary>Gets the server image URL.</summary>
    public string? Url { get; init; }

    /// <summary>Gets the remote source URL.</summary>
    public string? RemoteUrl { get; init; }

    /// <summary>Gets or sets additional provider response fields.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
