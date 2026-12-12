using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Radarr;

/// <summary>A custom-format score assigned by a quality profile.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrQualityProfileFormatItem
{
    /// <summary>Gets the item identifier when supplied.</summary>
    public int Id { get; init; }

    /// <summary>Gets the custom-format identifier used to join custom-format definitions.</summary>
    public int Format { get; init; }

    /// <summary>Gets the custom-format display name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the profile score; negative values are preserved.</summary>
    public int Score { get; init; }

    /// <summary>Gets or sets provider response fields without named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
