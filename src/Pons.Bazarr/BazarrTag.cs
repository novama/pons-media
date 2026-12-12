using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A tag assigned to movies or series.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrTag
{
    /// <summary>Gets the tag label.</summary>
    public string? Tag { get; init; }

    /// <summary>Gets or sets provider response fields without named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
