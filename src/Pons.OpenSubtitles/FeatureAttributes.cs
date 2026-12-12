using System.Text.Json.Serialization;
using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles;

/// <summary>The attributes of a movie, series or episode.</summary>
public sealed record FeatureAttributes
{
    /// <summary>Gets the feature id duplicated in the attributes.</summary>
    public int? FeatureId { get; init; }

    /// <summary>Gets the season count when supplied by the API.</summary>
    public int? SeasonsCount { get; init; }

    private readonly IReadOnlyList<string>? _titleAka;
    private readonly IReadOnlyList<FeatureSeason>? _seasons;
    private readonly IReadOnlyDictionary<string, int>? _subtitlesCounts;

    /// <summary>Gets the kind: <c>Movie</c>, <c>Tvshow</c> or <c>Episode</c>.</summary>
    public string? FeatureType { get; init; }

    /// <summary>Gets the title, as OpenSubtitles stores it (often in lower case).</summary>
    public string? Title { get; init; }

    /// <summary>Gets the title in the original language.</summary>
    public string? OriginalTitle { get; init; }

    /// <summary>Gets other titles it is known by.</summary>
    public IReadOnlyList<string> TitleAka
    {
        get => _titleAka ?? [];
        init => _titleAka = value;
    }

    /// <summary>Gets the year; <see langword="null" /> when unknown.</summary>
    [JsonConverter(typeof(LenientInt32Converter))]
    public int? Year { get; init; }

    /// <summary>Gets the IMDb id, as a number.</summary>
    public int? ImdbId { get; init; }

    /// <summary>Gets the TMDB id.</summary>
    public int? TmdbId { get; init; }

    /// <summary>Gets the title of the series of an episode.</summary>
    public string? ParentTitle { get; init; }

    /// <summary>Gets the IMDb id of the series of an episode.</summary>
    public int? ParentImdbId { get; init; }

    /// <summary>Gets the season of an episode.</summary>
    public int? SeasonNumber { get; init; }

    /// <summary>Gets the episode number within its season.</summary>
    public int? EpisodeNumber { get; init; }

    /// <summary>Gets the seasons of a series, with their episodes.</summary>
    public IReadOnlyList<FeatureSeason> Seasons
    {
        get => _seasons ?? [];
        init => _seasons = value;
    }

    /// <summary>Gets the number of subtitles, all languages together.</summary>
    public int SubtitlesCount { get; init; }

    /// <summary>Gets the number of subtitles by language code.</summary>
    public IReadOnlyDictionary<string, int> SubtitlesCounts
    {
        get => _subtitlesCounts ?? new Dictionary<string, int>();
        init => _subtitlesCounts = value;
    }

    /// <summary>Gets the address of its page on opensubtitles.com.</summary>
    public Uri? Url { get; init; }

    /// <summary>Gets the address of its poster on opensubtitles.com.</summary>
    public Uri? ImgUrl { get; init; }
}
