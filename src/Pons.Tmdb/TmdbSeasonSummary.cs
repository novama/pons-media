using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>A season in the details of a series.</summary>
public sealed record TmdbSeasonSummary
{
    /// <summary>Gets the TMDB id of the season.</summary>
    public int Id { get; init; }

    /// <summary>Gets the name, such as <c>Season 5</c> or <c>Specials</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the season number; 0 for specials.</summary>
    public int SeasonNumber { get; init; }

    /// <summary>Gets the number of episodes.</summary>
    public int EpisodeCount { get; init; }

    /// <summary>Gets the air date of its first episode, <c>yyyy-MM-dd</c>; empty when unknown.</summary>
    public string? AirDate { get; init; }

    /// <summary>Gets the synopsis in the requested language.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the path of the poster, for <see cref="TmdbImageConfiguration.ImageUrl" />.</summary>
    public string? PosterPath { get; init; }

    /// <summary>Gets the show id value.</summary>
    [JsonPropertyName("show_id")]
    public int? ShowId { get; init; }

    /// <summary>Gets the vote average value.</summary>
    [JsonPropertyName("vote_average")]
    public double? VoteAverage { get; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
