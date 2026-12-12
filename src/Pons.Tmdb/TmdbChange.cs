using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Change data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbChange
{
    /// <summary>Gets the key value.</summary>
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    /// <summary>Gets the items value.</summary>
    [JsonPropertyName("items")]
    public IReadOnlyList<TmdbChangeItem> Items { get => field ?? []; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
