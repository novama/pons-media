using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>List Summary data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbListSummary
{
    /// <summary>Gets the description value.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Gets the favorite count value.</summary>
    [JsonPropertyName("favorite_count")]
    public int? FavoriteCount { get; init; }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets the item count value.</summary>
    [JsonPropertyName("item_count")]
    public int? ItemCount { get; init; }

    /// <summary>Gets the iso 639 1 value.</summary>
    [JsonPropertyName("iso_639_1")]
    public string? Iso6391 { get; init; }

    /// <summary>Gets the list type value.</summary>
    [JsonPropertyName("list_type")]
    public string? ListType { get; init; }

    /// <summary>Gets the name value.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets the poster path value.</summary>
    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    /// <summary>Gets the iso 3166 1 value.</summary>
    [JsonPropertyName("iso_3166_1")]
    public string? Iso31661 { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
