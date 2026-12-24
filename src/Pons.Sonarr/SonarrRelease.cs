namespace Pons.Sonarr;

/// <summary>An indexer release offered by Sonarr. The GUID may contain credentials.</summary>
public sealed record SonarrRelease
{
    /// <summary>Gets the opaque release identifier. Keep it out of logs and exception messages.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1720:Identifier contains type name",
        Justification = "Guid is the provider's opaque release identifier.")]
    public string? Guid { get; init; }

    /// <summary>Gets the Indexer value reported by Sonarr.</summary>
    public string? Indexer { get; init; }

    /// <summary>Gets the Title value reported by Sonarr.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the Protocol value reported by Sonarr.</summary>
    public string? Protocol { get; init; }

    /// <summary>Gets the InfoHash value reported by Sonarr.</summary>
    public string? InfoHash { get; init; }

    /// <summary>Gets the IndexerId value reported by Sonarr.</summary>
    public int IndexerId { get; init; }

    /// <summary>Gets the Quality value reported by Sonarr.</summary>
    public SonarrQualityInfo? Quality { get; init; }

    /// <summary>Gets the size in bytes.</summary>
    public long Size { get; init; }

    /// <summary>Gets the Seeders value reported by Sonarr.</summary>
    public int? Seeders { get; init; }

    /// <summary>Gets the Leechers value reported by Sonarr.</summary>
    public int? Leechers { get; init; }

    /// <summary>Gets the PublishDate value reported by Sonarr.</summary>
    public DateTimeOffset? PublishDate { get; init; }

    /// <summary>Gets the Approved value reported by Sonarr.</summary>
    public bool Approved { get; init; }

    /// <summary>Gets the Rejected value reported by Sonarr.</summary>
    public bool Rejected { get; init; }

    /// <summary>Gets the TemporarilyRejected value reported by Sonarr.</summary>
    public bool TemporarilyRejected { get; init; }

    /// <summary>Gets the DownloadAllowed value reported by Sonarr.</summary>
    public bool DownloadAllowed { get; init; }

    /// <summary>Gets the Rejections values reported by Sonarr.</summary>
    public IReadOnlyList<string> Rejections { get => field ?? []; init; } = [];

    /// <summary>Gets the FullSeason value reported by Sonarr.</summary>
    public bool FullSeason { get; init; }

    /// <summary>Gets the season parsed from the release name.</summary>
    public int SeasonNumber { get; init; }

    /// <summary>Gets the EpisodeNumbers values reported by Sonarr.</summary>
    public IReadOnlyList<int> EpisodeNumbers { get => field ?? []; init; } = [];

    /// <summary>Gets the MappedSeriesId value reported by Sonarr.</summary>
    public int? MappedSeriesId { get; init; }

    /// <summary>Gets the MappedSeasonNumber value reported by Sonarr.</summary>
    public int? MappedSeasonNumber { get; init; }

    /// <summary>Gets the MappedEpisodeNumbers value reported by Sonarr.</summary>
    public IReadOnlyList<int>? MappedEpisodeNumbers { get; init; }

    /// <summary>Gets the MappedEpisodeInfo value reported by Sonarr.</summary>
    public IReadOnlyList<SonarrReleaseEpisode>? MappedEpisodeInfo { get; init; }

    /// <summary>Gets the EpisodeRequested value reported by Sonarr.</summary>
    public bool EpisodeRequested { get; init; }

    /// <summary>Gets the languages inferred by Sonarr from the release.</summary>
    public IReadOnlyList<SonarrLanguage> Languages { get => field ?? []; init; } = [];

    /// <summary>Gets the custom formats matched by the release.</summary>
    public IReadOnlyList<SonarrCustomFormat> CustomFormats { get => field ?? []; init; } = [];

    /// <summary>Gets the provider's custom-format score, which may be negative.</summary>
    public int CustomFormatScore { get; init; }

    /// <summary>Returns a diagnostic label without release data.</summary>
    public override string ToString() => nameof(SonarrRelease);
}
