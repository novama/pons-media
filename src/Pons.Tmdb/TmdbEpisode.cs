using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>The details of one episode.</summary>
public sealed record TmdbEpisode
{
    /// <summary>Gets the TMDB id of the episode.</summary>
    public int Id { get; init; }

    /// <summary>Gets the episode title in the requested language.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the synopsis in the requested language.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the season number.</summary>
    public int SeasonNumber { get; init; }

    /// <summary>Gets the episode number within its season.</summary>
    public int EpisodeNumber { get; init; }

    /// <summary>Gets the air date, <c>yyyy-MM-dd</c>; empty when unknown.</summary>
    public string? AirDate { get; init; }

    /// <summary>Gets the running time in minutes, when known.</summary>
    public int? Runtime { get; init; }

    /// <summary>Gets the path of a still from the episode, for <see cref="TmdbImageConfiguration.ImageUrl" />.</summary>
    public string? StillPath { get; init; }

    /// <summary>Gets the average vote, from 0 to 10.</summary>
    public double VoteAverage { get; init; }

    /// <summary>Gets the number of votes.</summary>
    public int VoteCount { get; init; }

    /// <summary>Gets the production code value.</summary>
    [JsonPropertyName("production_code")]
    public string? ProductionCode { get; init; }

    /// <summary>Gets the show id value.</summary>
    [JsonPropertyName("show_id")]
    public int? ShowId { get; init; }

    /// <summary>Gets the episode type value.</summary>
    [JsonPropertyName("episode_type")]
    public string? EpisodeType { get; init; }

    /// <summary>Gets the crew value.</summary>
    [JsonPropertyName("crew")]
    public IReadOnlyList<TmdbEpisodeCrew> Crew { get => field ?? []; init; }

    /// <summary>Gets the guest stars value.</summary>
    [JsonPropertyName("guest_stars")]
    public IReadOnlyList<TmdbEpisodeGuestStar> GuestStars { get => field ?? []; init; }

    /// <summary>Gets the order value.</summary>
    [JsonPropertyName("order")]
    public int? Order { get; init; }

    /// <summary>Gets videos when requested with append_to_response.</summary>
    public TmdbVideos? Videos { get; init; }

    /// <summary>Gets images when requested with append_to_response.</summary>
    public TmdbImages? Images { get; init; }

    /// <summary>Gets credits when requested with append_to_response.</summary>
    public TmdbCredits? Credits { get; init; }

    /// <summary>Gets external ids when requested with append_to_response.</summary>
    public TmdbExternalIds? ExternalIds { get; init; }

    /// <summary>Gets translations when requested with append_to_response.</summary>
    public TmdbTranslations? Translations { get; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
