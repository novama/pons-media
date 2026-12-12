namespace Pons.Sonarr;

/// <summary>A HistoryItem response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrHistoryItem
{
    /// <summary>Gets the Id value reported by Sonarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the SeriesId value reported by Sonarr.</summary>
    public int? SeriesId { get; init; }

    /// <summary>Gets the EpisodeId value reported by Sonarr.</summary>
    public int? EpisodeId { get; init; }

    /// <summary>Gets the SourceTitle value reported by Sonarr.</summary>
    public string? SourceTitle { get; init; }

    /// <summary>Gets the Date value reported by Sonarr.</summary>
    public DateTimeOffset? Date { get; init; }

    /// <summary>Gets the EventType value reported by Sonarr.</summary>
    public string? EventType { get; init; }

    /// <summary>Gets the DownloadId value reported by Sonarr.</summary>
    public string? DownloadId { get; init; }

    /// <summary>Gets the Quality value reported by Sonarr.</summary>
    public SonarrQualityInfo? Quality { get; init; }

    /// <summary>Gets the Data value reported by Sonarr.</summary>
    public IReadOnlyDictionary<string, string?> Data
    {
        get => field ?? new Dictionary<string, string?>();
        init;
    } = new Dictionary<string, string?>();

    /// <summary>Gets related series data when included by the server.</summary>
    public SonarrSeries? Series { get; init; }

    /// <summary>Gets related episode data when included by the server.</summary>
    public SonarrEpisode? Episode { get; init; }

    /// <summary>Gets reported language identities.</summary>
    public IReadOnlyList<SonarrLanguage> Languages { get => field ?? []; init; }

    /// <summary>Gets matched custom formats when supplied.</summary>
    public IReadOnlyList<SonarrCustomFormat> CustomFormats { get => field ?? []; init; }

    /// <summary>Gets the reported custom-format score, including negative values.</summary>
    public int CustomFormatScore { get; init; }

    /// <summary>Gets the server-reported cutoff status when supplied.</summary>
    public bool QualityCutoffNotMet { get; init; }
}
