using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A HealthIssue response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrHealthIssue
{
    /// <summary>Gets the affected object value reported by Bazarr.</summary>
    [JsonPropertyName("object")]
    public string? Subject { get; init; }

    /// <summary>Gets the Issue value reported by Bazarr.</summary>
    public string? Issue { get; init; }
}
