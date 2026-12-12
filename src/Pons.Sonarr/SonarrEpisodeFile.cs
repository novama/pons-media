namespace Pons.Sonarr;

/// <summary>EpisodeFile data reported by Sonarr.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record SonarrEpisodeFile
{
    /// <summary>Gets the file identifier.</summary>
    public int Id { get; init; }

    /// <summary>Gets the series identifier.</summary>
    public int SeriesId { get; init; }

    /// <summary>Gets the path relative to the media root.</summary>
    public string? RelativePath { get; init; }

    /// <summary>Gets the server-local absolute path.</summary>
    public string? Path { get; init; }

    /// <summary>Gets the file size in bytes.</summary>
    public long Size { get; init; }

    /// <summary>Gets the addition timestamp.</summary>
    public DateTimeOffset? DateAdded { get; init; }

    /// <summary>Gets the original release name.</summary>
    public string? SceneName { get; init; }

    /// <summary>Gets the release group.</summary>
    public string? ReleaseGroup { get; init; }

    /// <summary>Gets the file quality and revision.</summary>
    public SonarrQualityInfo? Quality { get; init; }

    /// <summary>Gets the languages.</summary>
    public IReadOnlyList<SonarrLanguage> Languages { get => field ?? []; init; } = [];

    /// <summary>Gets the matching custom formats.</summary>
    public IReadOnlyList<SonarrCustomFormatSummary> CustomFormats { get => field ?? []; init; } = [];

    /// <summary>Gets the custom-format score.</summary>
    public int CustomFormatScore { get; init; }

    /// <summary>Gets the audio/video metadata.</summary>
    public SonarrMediaInfo? MediaInfo { get; init; }

    /// <summary>Gets whether the file falls below the quality cutoff.</summary>
    public bool QualityCutoffNotMet { get; init; }

    /// <summary>Gets the season number.</summary>
    public int SeasonNumber { get; init; }

    /// <summary>Gets the server-defined release type.</summary>
    public string? ReleaseType { get; init; }
}
