using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Aggregate Credits data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbAggregateCredits
{
    /// <summary>Gets the cast value.</summary>
    [JsonPropertyName("cast")]
    public IReadOnlyList<TmdbAggregateCreditsCast> Cast { get => field ?? []; init; }

    /// <summary>Gets the crew value.</summary>
    [JsonPropertyName("crew")]
    public IReadOnlyList<TmdbAggregateCreditsCrew> Crew { get => field ?? []; init; }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
