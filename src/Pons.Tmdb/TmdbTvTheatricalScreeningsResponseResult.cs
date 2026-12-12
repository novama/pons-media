using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Tv Theatrical Screenings Response Result data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbTvTheatricalScreeningsResponseResult
{
    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets the episode number value.</summary>
    [JsonPropertyName("episode_number")]
    public int? EpisodeNumber { get; init; }

    /// <summary>Gets the season number value.</summary>
    [JsonPropertyName("season_number")]
    public int? SeasonNumber { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
