using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Episode Group Response data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbEpisodeGroupResponse
{
    /// <summary>Gets the description value.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Gets the episode count value.</summary>
    [JsonPropertyName("episode_count")]
    public int? EpisodeCount { get; init; }

    /// <summary>Gets the group count value.</summary>
    [JsonPropertyName("group_count")]
    public int? GroupCount { get; init; }

    /// <summary>Gets the groups value.</summary>
    [JsonPropertyName("groups")]
    public IReadOnlyList<TmdbEpisodeGroupResponseGroup> Groups { get => field ?? []; init; }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Gets the name value.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets the network value.</summary>
    [JsonPropertyName("network")]
    public TmdbEpisodeGroupResponseNetwork? Network { get; init; }

    /// <summary>Gets the type value.</summary>
    [JsonPropertyName("type")]
    public int? Type { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
