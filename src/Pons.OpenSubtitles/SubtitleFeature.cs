namespace Pons.OpenSubtitles;

/// <summary>The movie or episode a subtitle is for.</summary>
public sealed record SubtitleFeature
{
    /// <summary>Gets the OpenSubtitles feature id.</summary>
    public int? FeatureId { get; init; }

    /// <summary>Gets the formatted movie or episode name.</summary>
    public string? MovieName { get; init; }

    /// <summary>Gets the series title for an episode.</summary>
    public string? ParentTitle { get; init; }

    /// <summary>Gets the OpenSubtitles series id.</summary>
    public int? ParentFeatureId { get; init; }

    /// <summary>Gets the kind: <c>Movie</c>, <c>Episode</c> or <c>Tvshow</c>.</summary>
    public string? FeatureType { get; init; }

    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the year.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the IMDb id, as a number.</summary>
    public int? ImdbId { get; init; }

    /// <summary>Gets the TMDB id.</summary>
    public int? TmdbId { get; init; }

    /// <summary>Gets the season of an episode.</summary>
    public int? SeasonNumber { get; init; }

    /// <summary>Gets the episode number within its season.</summary>
    public int? EpisodeNumber { get; init; }

    /// <summary>Gets the IMDb id of the series.</summary>
    public int? ParentImdbId { get; init; }

    /// <summary>Gets the TMDB id of the series.</summary>
    public int? ParentTmdbId { get; init; }
}
