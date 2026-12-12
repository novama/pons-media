using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Sonarr;

/// <summary>A custom-format definition and its matching rules.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrCustomFormat
{
    /// <summary>Gets the custom-format identifier.</summary>
    public int Id { get; init; }

    /// <summary>Gets the format name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets whether the format name participates in configured renaming.</summary>
    public bool IncludeCustomFormatWhenRenaming { get; init; }

    /// <summary>Gets the matching specifications.</summary>
    public IReadOnlyList<SonarrCustomFormatSpecification> Specifications { get => field ?? []; init; }

    /// <summary>Gets or sets provider response fields without named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
