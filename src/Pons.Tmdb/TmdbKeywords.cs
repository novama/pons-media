using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Keywords data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbKeywords
{
    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets the keywords value.</summary>
    [JsonPropertyName("keywords")]
    public IReadOnlyList<TmdbKeyword> Keywords { get => field ?? []; init; }

    /// <summary>Gets the results value.</summary>
    [JsonPropertyName("results")]
    public IReadOnlyList<TmdbKeywordsResult> Results { get => field ?? []; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
