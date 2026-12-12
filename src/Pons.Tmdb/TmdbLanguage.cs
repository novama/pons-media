using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Language data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbLanguage
{
    /// <summary>Gets the iso 639 1 value.</summary>
    [JsonPropertyName("iso_639_1")]
    public string? Iso6391 { get; init; }

    /// <summary>Gets the english name value.</summary>
    [JsonPropertyName("english_name")]
    public string? EnglishName { get; init; }

    /// <summary>Gets the name value.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
