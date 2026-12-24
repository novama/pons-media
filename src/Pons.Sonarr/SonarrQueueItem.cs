using System.Text.Json.Serialization;

namespace Pons.Sonarr;

/// <summary>A QueueItem response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrQueueItem
{
    /// <summary>Gets the Id value reported by Sonarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets whether the download client reports a post-import category. Null means unspecified.</summary>
    public bool? DownloadClientHasPostImportCategory { get; init; }

    /// <summary>Gets the SeriesId value reported by Sonarr.</summary>
    public int? SeriesId { get; init; }

    /// <summary>Gets the EpisodeId value reported by Sonarr.</summary>
    public int? EpisodeId { get; init; }

    /// <summary>Gets the Title value reported by Sonarr.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the Size value reported by Sonarr.</summary>
    public double Size { get; init; }

    /// <summary>Gets the SizeLeft value reported by Sonarr.</summary>
    [JsonPropertyName("sizeleft")]
    public double SizeLeft { get; init; }

    /// <summary>Gets the TimeLeft value reported by Sonarr.</summary>
    [JsonPropertyName("timeleft")]
    public string? TimeLeft { get; init; }

    /// <summary>Gets the EstimatedCompletionTime value reported by Sonarr.</summary>
    public DateTimeOffset? EstimatedCompletionTime { get; init; }

    /// <summary>Gets the Status value reported by Sonarr.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the TrackedDownloadStatus value reported by Sonarr.</summary>
    public string? TrackedDownloadStatus { get; init; }

    /// <summary>Gets the TrackedDownloadState value reported by Sonarr.</summary>
    public string? TrackedDownloadState { get; init; }

    /// <summary>Gets the ErrorMessage value reported by Sonarr.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Gets the DownloadId value reported by Sonarr.</summary>
    public string? DownloadId { get; init; }

    /// <summary>Gets the DownloadClient value reported by Sonarr.</summary>
    public string? DownloadClient { get; init; }

    /// <summary>Gets the Indexer value reported by Sonarr.</summary>
    public string? Indexer { get; init; }

    /// <summary>Gets the OutputPath value reported by Sonarr.</summary>
    public string? OutputPath { get; init; }

    /// <summary>Gets the Quality value reported by Sonarr.</summary>
    public SonarrQualityInfo? Quality { get; init; }

    /// <summary>Gets detailed download/import diagnostics.</summary>
    public IReadOnlyList<SonarrDownloadStatusMessage> StatusMessages { get => field ?? []; init; } = [];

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

    /// <summary>Gets the reported download protocol without restricting future values.</summary>
    public string? Protocol { get; init; }

    /// <summary>Gets when the queue entry was added.</summary>
    public DateTimeOffset? Added { get; init; }

    /// <summary>Gets the related season number when supplied.</summary>
    public int? SeasonNumber { get; init; }

    /// <summary>Gets whether the related episode already has a file.</summary>
    public bool EpisodeHasFile { get; init; }
}
