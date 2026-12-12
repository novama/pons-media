using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Sonarr;

/// <summary>A named custom-format matching value, which can have different JSON types.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrCustomFormatField
{
    /// <summary>Gets the field identifier.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the display label.</summary>
    public string? Label { get; init; }

    /// <summary>Gets the display order.</summary>
    public int Order { get; init; }

    /// <summary>Gets the server field type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the field help text.</summary>
    public string? HelpText { get; init; }

    /// <summary>Gets whether the field is advanced.</summary>
    public bool Advanced { get; init; }

    /// <summary>Gets the original JSON value, including strings, numbers, booleans, arrays or objects.</summary>
    public JsonElement? Value { get; init; }

    /// <summary>Gets or sets provider response fields without named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
