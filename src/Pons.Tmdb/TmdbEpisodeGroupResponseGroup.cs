using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Episode Group Response Group data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbEpisodeGroupResponseGroup
{
    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Gets the name value.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets the order value.</summary>
    [JsonPropertyName("order")]
    public int? Order { get; init; }

    /// <summary>Gets the episodes value.</summary>
    [JsonPropertyName("episodes")]
    public IReadOnlyList<TmdbEpisode> Episodes { get => field ?? []; init; }

    /// <summary>Gets the locked value.</summary>
    [JsonPropertyName("locked")]
    public bool? Locked { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
