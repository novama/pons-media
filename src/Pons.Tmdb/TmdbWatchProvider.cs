using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Watch Provider data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbWatchProvider
{
    /// <summary>Gets the provider id value.</summary>
    [JsonPropertyName("provider_id")]
    public int? ProviderId { get; init; }

    /// <summary>Gets the provider name value.</summary>
    [JsonPropertyName("provider_name")]
    public string? ProviderName { get; init; }

    /// <summary>Gets the logo path value.</summary>
    [JsonPropertyName("logo_path")]
    public string? LogoPath { get; init; }

    /// <summary>Gets the display priority value.</summary>
    [JsonPropertyName("display_priority")]
    public int? DisplayPriority { get; init; }

    /// <summary>Gets the display priorities value.</summary>
    [JsonPropertyName("display_priorities")]
    public IReadOnlyDictionary<string, int>? DisplayPriorities { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
