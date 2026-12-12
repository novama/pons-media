namespace Pons.Sonarr;

/// <summary>Selects episodes by series, episode identifiers or file identifier, with optional related data.</summary>
/// <remarks>Exactly one selector is required. Do not mutate identifier collections during a request.</remarks>
public sealed record SonarrEpisodeQuery
{
    /// <summary>Gets a positive series identifier; it can be combined with SeasonNumber.</summary>
    public int? SeriesId { get; init; }

    /// <summary>Gets a nonnegative season number within SeriesId; zero selects specials.</summary>
    public int? SeasonNumber { get; init; }

    /// <summary>Gets positive episode identifiers, sent using repeated episodeIds keys.</summary>
    public IReadOnlyList<int> EpisodeIds { get => field ?? []; init; }

    /// <summary>Gets a positive episode-file identifier; a multi-episode file can match multiple episodes.</summary>
    public int? EpisodeFileId { get; init; }

    /// <summary>Gets whether related series data is requested.</summary>
    public bool? IncludeSeries { get; init; }

    /// <summary>Gets whether related episode-file data is requested.</summary>
    public bool? IncludeEpisodeFile { get; init; }

    /// <summary>Gets whether episode artwork is requested.</summary>
    public bool? IncludeImages { get; init; }
}
