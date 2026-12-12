using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Certification data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbCertification
{
    /// <summary>Gets the certification value.</summary>
    [JsonPropertyName("certification")]
    public string? Certification { get; init; }

    /// <summary>Gets the meaning value.</summary>
    [JsonPropertyName("meaning")]
    public string? Meaning { get; init; }

    /// <summary>Gets the order value.</summary>
    [JsonPropertyName("order")]
    public int? Order { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
