namespace Pons.OpenSubtitles;

/// <summary>An episode of a season in <c>GET /features</c>.</summary>
public sealed record FeatureEpisode
{
    /// <summary>Gets the episode number within its season.</summary>
    public int EpisodeNumber { get; init; }

    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the OpenSubtitles feature id of the episode.</summary>
    public int? FeatureId { get; init; }

    /// <summary>Gets the IMDb id of the episode, as a number.</summary>
    public int? FeatureImdbId { get; init; }
}
