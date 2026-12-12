using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Videos Result data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbVideosResult
{
    /// <summary>Gets the iso 639 1 value.</summary>
    [JsonPropertyName("iso_639_1")]
    public string? Iso6391 { get; init; }

    /// <summary>Gets the iso 3166 1 value.</summary>
    [JsonPropertyName("iso_3166_1")]
    public string? Iso31661 { get; init; }

    /// <summary>Gets the name value.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets the key value.</summary>
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    /// <summary>Gets the site value.</summary>
    [JsonPropertyName("site")]
    public string? Site { get; init; }

    /// <summary>Gets the size value.</summary>
    [JsonPropertyName("size")]
    public int? Size { get; init; }

    /// <summary>Gets the type value.</summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>Gets the official value.</summary>
    [JsonPropertyName("official")]
    public bool? Official { get; init; }

    /// <summary>Gets the published at value.</summary>
    [JsonPropertyName("published_at")]
    public string? PublishedAt { get; init; }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
