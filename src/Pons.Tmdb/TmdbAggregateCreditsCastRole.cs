using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Aggregate Credits Cast Role data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbAggregateCreditsCastRole
{
    /// <summary>Gets the credit id value.</summary>
    [JsonPropertyName("credit_id")]
    public string? CreditId { get; init; }

    /// <summary>Gets the character value.</summary>
    [JsonPropertyName("character")]
    public string? Character { get; init; }

    /// <summary>Gets the episode count value.</summary>
    [JsonPropertyName("episode_count")]
    public int? EpisodeCount { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
