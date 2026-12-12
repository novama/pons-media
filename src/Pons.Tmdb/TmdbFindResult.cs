using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>The results of <c>find/{external_id}</c>.</summary>
public sealed record TmdbFindResult
{
    private readonly IReadOnlyList<TmdbMovieResult>? _movieResults;
    private readonly IReadOnlyList<TmdbTvResult>? _tvResults;

    /// <summary>Gets the movies with that id.</summary>
    public IReadOnlyList<TmdbMovieResult> MovieResults
    {
        get => _movieResults ?? [];
        init => _movieResults = value;
    }

    /// <summary>Gets the series with that id.</summary>
    public IReadOnlyList<TmdbTvResult> TvResults
    {
        get => _tvResults ?? [];
        init => _tvResults = value;
    }

    /// <summary>Gets the person results value.</summary>
    [JsonPropertyName("person_results")]
    public IReadOnlyList<TmdbPersonResult> PersonResults { get => field ?? []; init; }

    /// <summary>Gets the tv episode results value.</summary>
    [JsonPropertyName("tv_episode_results")]
    public IReadOnlyList<TmdbEpisode> TvEpisodeResults { get => field ?? []; init; }

    /// <summary>Gets the tv season results value.</summary>
    [JsonPropertyName("tv_season_results")]
    public IReadOnlyList<TmdbSeasonSummary> TvSeasonResults { get => field ?? []; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
