using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Watch Availability data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbWatchAvailability
{
    /// <summary>Gets the link value.</summary>
    [JsonPropertyName("link")]
    public string? Link { get; init; }

    /// <summary>Gets the flatrate value.</summary>
    [JsonPropertyName("flatrate")]
    public IReadOnlyList<TmdbWatchProvider> Flatrate { get => field ?? []; init; }

    /// <summary>Gets the rent value.</summary>
    [JsonPropertyName("rent")]
    public IReadOnlyList<TmdbWatchProvider> Rent { get => field ?? []; init; }

    /// <summary>Gets the buy value.</summary>
    [JsonPropertyName("buy")]
    public IReadOnlyList<TmdbWatchProvider> Buy { get => field ?? []; init; }

    /// <summary>Gets the free value.</summary>
    [JsonPropertyName("free")]
    public IReadOnlyList<TmdbWatchProvider> Free { get => field ?? []; init; }

    /// <summary>Gets the ads value.</summary>
    [JsonPropertyName("ads")]
    public IReadOnlyList<TmdbWatchProvider> Ads { get => field ?? []; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
