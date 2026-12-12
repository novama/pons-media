using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>The details of a season, with its episodes.</summary>
public sealed record TmdbSeason
{
    private readonly IReadOnlyList<TmdbEpisode>? _episodes;

    /// <summary>Gets the TMDB id of the season.</summary>
    public int Id { get; init; }

    /// <summary>Gets the name, such as <c>Season 5</c> or <c>Specials</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the season number; 0 for specials.</summary>
    public int SeasonNumber { get; init; }

    /// <summary>Gets the air date of its first episode, <c>yyyy-MM-dd</c>; empty when unknown.</summary>
    public string? AirDate { get; init; }

    /// <summary>Gets the synopsis in the requested language.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the path of the poster, for <see cref="TmdbImageConfiguration.ImageUrl" />.</summary>
    public string? PosterPath { get; init; }

    /// <summary>Gets the episodes, in order.</summary>
    public IReadOnlyList<TmdbEpisode> Episodes
    {
        get => _episodes ?? [];
        init => _episodes = value;
    }

    /// <summary>Gets the  id value.</summary>
    [JsonPropertyName("_id")]
    public string? InternalId { get; init; }

    /// <summary>Gets the networks value.</summary>
    [JsonPropertyName("networks")]
    public IReadOnlyList<TmdbNetworkSummary> Networks { get => field ?? []; init; }

    /// <summary>Gets the vote average value.</summary>
    [JsonPropertyName("vote_average")]
    public double? VoteAverage { get; init; }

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

    /// <summary>Gets aggregate credits when requested with append_to_response.</summary>
    public TmdbAggregateCredits? AggregateCredits { get; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
