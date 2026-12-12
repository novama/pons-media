using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Sonarr;

/// <summary>A matching specification within a custom format.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrCustomFormatSpecification
{
    /// <summary>Gets the specification identifier when supplied.</summary>
    public int Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the server implementation identifier.</summary>
    public string? Implementation { get; init; }

    /// <summary>Gets the implementation display name.</summary>
    public string? ImplementationName { get; init; }

    /// <summary>Gets the provider documentation link.</summary>
    public string? InfoLink { get; init; }

    /// <summary>Gets whether matching is negated.</summary>
    public bool Negate { get; init; }

    /// <summary>Gets whether matching is required.</summary>
    public bool Required { get; init; }

    /// <summary>Gets the specification field values.</summary>
    public IReadOnlyList<SonarrCustomFormatField> Fields { get => field ?? []; init; }

    /// <summary>Gets or sets provider response fields without named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
