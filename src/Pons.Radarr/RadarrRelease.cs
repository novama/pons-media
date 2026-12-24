namespace Pons.Radarr;

/// <summary>An indexer release offered by Radarr. The GUID may contain credentials.</summary>
public sealed record RadarrRelease
{
    /// <summary>Gets the opaque release identifier. Keep it out of logs and exception messages.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1720:Identifier contains type name",
        Justification = "Guid is the provider's opaque release identifier.")]
    public string? Guid { get; init; }

    /// <summary>Gets the Indexer value reported by Radarr.</summary>
    public string? Indexer { get; init; }

    /// <summary>Gets the Title value reported by Radarr.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the Protocol value reported by Radarr.</summary>
    public string? Protocol { get; init; }

    /// <summary>Gets the InfoHash value reported by Radarr.</summary>
    public string? InfoHash { get; init; }

    /// <summary>Gets the IndexerId value reported by Radarr.</summary>
    public int IndexerId { get; init; }

    /// <summary>Gets the Quality value reported by Radarr.</summary>
    public RadarrQualityInfo? Quality { get; init; }

    /// <summary>Gets the size in bytes.</summary>
    public long Size { get; init; }

    /// <summary>Gets the Seeders value reported by Radarr.</summary>
    public int? Seeders { get; init; }

    /// <summary>Gets the Leechers value reported by Radarr.</summary>
    public int? Leechers { get; init; }

    /// <summary>Gets the PublishDate value reported by Radarr.</summary>
    public DateTimeOffset? PublishDate { get; init; }

    /// <summary>Gets the Approved value reported by Radarr.</summary>
    public bool Approved { get; init; }

    /// <summary>Gets the Rejected value reported by Radarr.</summary>
    public bool Rejected { get; init; }

    /// <summary>Gets the TemporarilyRejected value reported by Radarr.</summary>
    public bool TemporarilyRejected { get; init; }

    /// <summary>Gets the DownloadAllowed value reported by Radarr.</summary>
    public bool DownloadAllowed { get; init; }

    /// <summary>Gets the Rejections values reported by Radarr.</summary>
    public IReadOnlyList<string> Rejections { get => field ?? []; init; } = [];

    /// <summary>Gets the MappedMovieId value reported by Radarr.</summary>
    public int? MappedMovieId { get; init; }

    /// <summary>Gets the languages inferred by Radarr from the release.</summary>
    public IReadOnlyList<RadarrLanguage> Languages { get => field ?? []; init; } = [];

    /// <summary>Gets the custom formats matched by the release.</summary>
    public IReadOnlyList<RadarrCustomFormat> CustomFormats { get => field ?? []; init; } = [];

    /// <summary>Gets the provider's custom-format score, which may be negative.</summary>
    public int CustomFormatScore { get; init; }

    /// <summary>Gets the recorded grab and failure timestamps for this release, when supplied.</summary>
    public RadarrReleaseHistory? History { get; init; }

    /// <summary>Returns a diagnostic label without release data.</summary>
    public override string ToString() => nameof(RadarrRelease);
}
