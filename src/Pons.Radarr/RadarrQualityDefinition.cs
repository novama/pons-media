using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Radarr;

/// <summary>Quality identity and file-size limits used by the server.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrQualityDefinition
{
    /// <summary>Gets the quality identity.</summary>
    public RadarrQuality? Quality { get; init; }

    /// <summary>Gets the definition identifier.</summary>
    public int Id { get; init; }

    /// <summary>Gets the display title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the quality ordering weight.</summary>
    public int Weight { get; init; }

    /// <summary>Gets the minimum size in megabytes per minute.</summary>
    public double? MinSize { get; init; }

    /// <summary>Gets the maximum size in megabytes per minute; null means no upper limit.</summary>
    public double? MaxSize { get; init; }

    /// <summary>Gets the preferred size in megabytes per minute.</summary>
    public double? PreferredSize { get; init; }

    /// <summary>Gets or sets provider response fields without named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
