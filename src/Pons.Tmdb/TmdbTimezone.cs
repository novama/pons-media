using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Timezone data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbTimezone
{
    /// <summary>Gets the iso 3166 1 value.</summary>
    [JsonPropertyName("iso_3166_1")]
    public string? Iso31661 { get; init; }

    /// <summary>Gets the zones value.</summary>
    [JsonPropertyName("zones")]
    public IReadOnlyList<string> Zones { get => field ?? []; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
