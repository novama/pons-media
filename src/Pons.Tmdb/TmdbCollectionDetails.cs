using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Collection data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbCollectionDetails
{
    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets the name value.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets the original language value.</summary>
    [JsonPropertyName("original_language")]
    public string? OriginalLanguage { get; init; }

    /// <summary>Gets the original name value.</summary>
    [JsonPropertyName("original_name")]
    public string? OriginalName { get; init; }

    /// <summary>Gets the overview value.</summary>
    [JsonPropertyName("overview")]
    public string? Overview { get; init; }

    /// <summary>Gets the poster path value.</summary>
    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    /// <summary>Gets the backdrop path value.</summary>
    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; init; }

    /// <summary>Gets the parts value.</summary>
    [JsonPropertyName("parts")]
    public IReadOnlyList<TmdbCollectionPart> Parts { get => field ?? []; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
