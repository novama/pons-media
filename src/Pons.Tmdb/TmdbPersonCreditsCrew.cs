using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Person Credits Crew data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbPersonCreditsCrew
{
    /// <summary>Gets the adult value.</summary>
    [JsonPropertyName("adult")]
    public bool? Adult { get; init; }

    /// <summary>Gets the backdrop path value.</summary>
    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; init; }

    /// <summary>Gets the genre ids value.</summary>
    [JsonPropertyName("genre_ids")]
    public IReadOnlyList<int> GenreIds { get => field ?? []; init; }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets the original language value.</summary>
    [JsonPropertyName("original_language")]
    public string? OriginalLanguage { get; init; }

    /// <summary>Gets the original title value.</summary>
    [JsonPropertyName("original_title")]
    public string? OriginalTitle { get; init; }

    /// <summary>Gets the overview value.</summary>
    [JsonPropertyName("overview")]
    public string? Overview { get; init; }

    /// <summary>Gets the popularity value.</summary>
    [JsonPropertyName("popularity")]
    public double? Popularity { get; init; }

    /// <summary>Gets the poster path value.</summary>
    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    /// <summary>Gets the release date value.</summary>
    [JsonPropertyName("release_date")]
    public string? ReleaseDate { get; init; }

    /// <summary>Gets the title value.</summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>Gets the video value.</summary>
    [JsonPropertyName("video")]
    public bool? Video { get; init; }

    /// <summary>Gets the vote average value.</summary>
    [JsonPropertyName("vote_average")]
    public double? VoteAverage { get; init; }

    /// <summary>Gets the vote count value.</summary>
    [JsonPropertyName("vote_count")]
    public int? VoteCount { get; init; }

    /// <summary>Gets the credit id value.</summary>
    [JsonPropertyName("credit_id")]
    public string? CreditId { get; init; }

    /// <summary>Gets the department value.</summary>
    [JsonPropertyName("department")]
    public string? Department { get; init; }

    /// <summary>Gets the job value.</summary>
    [JsonPropertyName("job")]
    public string? Job { get; init; }

    /// <summary>Gets the media type value.</summary>
    [JsonPropertyName("media_type")]
    public string? MediaType { get; init; }

    /// <summary>Gets the origin country value.</summary>
    [JsonPropertyName("origin_country")]
    public IReadOnlyList<string> OriginCountry { get => field ?? []; init; }

    /// <summary>Gets the original name value.</summary>
    [JsonPropertyName("original_name")]
    public string? OriginalName { get; init; }

    /// <summary>Gets the first air date value.</summary>
    [JsonPropertyName("first_air_date")]
    public string? FirstAirDate { get; init; }

    /// <summary>Gets the name value.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets the episode count value.</summary>
    [JsonPropertyName("episode_count")]
    public int? EpisodeCount { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
