namespace Pons.Radarr;

/// <summary>A HistoryItem response from Radarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrHistoryItem
{
    /// <summary>Gets the Id value reported by Radarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the MovieId value reported by Radarr.</summary>
    public int? MovieId { get; init; }

    /// <summary>Gets the SourceTitle value reported by Radarr.</summary>
    public string? SourceTitle { get; init; }

    /// <summary>Gets the Date value reported by Radarr.</summary>
    public DateTimeOffset? Date { get; init; }

    /// <summary>Gets the EventType value reported by Radarr.</summary>
    public string? EventType { get; init; }

    /// <summary>Gets the DownloadId value reported by Radarr.</summary>
    public string? DownloadId { get; init; }

    /// <summary>Gets the Quality value reported by Radarr.</summary>
    public RadarrQualityInfo? Quality { get; init; }

    /// <summary>Gets the Data value reported by Radarr.</summary>
    public IReadOnlyDictionary<string, string?> Data
    {
        get => field ?? new Dictionary<string, string?>();
        init;
    } = new Dictionary<string, string?>();

    /// <summary>Gets related movie data when included by the server.</summary>
    public RadarrMovie? Movie { get; init; }

    /// <summary>Gets reported language identities.</summary>
    public IReadOnlyList<RadarrLanguage> Languages { get => field ?? []; init; }

    /// <summary>Gets matched custom formats when supplied.</summary>
    public IReadOnlyList<RadarrCustomFormat> CustomFormats { get => field ?? []; init; }

    /// <summary>Gets the reported custom-format score, including negative values.</summary>
    public int CustomFormatScore { get; init; }

    /// <summary>Gets the server-reported cutoff status when supplied.</summary>
    public bool QualityCutoffNotMet { get; init; }
}
