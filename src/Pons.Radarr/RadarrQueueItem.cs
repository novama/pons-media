using System.Text.Json.Serialization;

namespace Pons.Radarr;

/// <summary>A QueueItem response from Radarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrQueueItem
{
    /// <summary>Gets the Id value reported by Radarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets whether the download client reports a post-import category. Null means unspecified.</summary>
    public bool? DownloadClientHasPostImportCategory { get; init; }

    /// <summary>Gets the MovieId value reported by Radarr.</summary>
    public int? MovieId { get; init; }

    /// <summary>Gets the Title value reported by Radarr.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the Size value reported by Radarr.</summary>
    public double Size { get; init; }

    /// <summary>Gets the SizeLeft value reported by Radarr.</summary>
    [JsonPropertyName("sizeleft")]
    public double SizeLeft { get; init; }

    /// <summary>Gets the TimeLeft value reported by Radarr.</summary>
    [JsonPropertyName("timeleft")]
    public string? TimeLeft { get; init; }

    /// <summary>Gets the EstimatedCompletionTime value reported by Radarr.</summary>
    public DateTimeOffset? EstimatedCompletionTime { get; init; }

    /// <summary>Gets the Status value reported by Radarr.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the TrackedDownloadStatus value reported by Radarr.</summary>
    public string? TrackedDownloadStatus { get; init; }

    /// <summary>Gets the TrackedDownloadState value reported by Radarr.</summary>
    public string? TrackedDownloadState { get; init; }

    /// <summary>Gets the ErrorMessage value reported by Radarr.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Gets the DownloadId value reported by Radarr.</summary>
    public string? DownloadId { get; init; }

    /// <summary>Gets the DownloadClient value reported by Radarr.</summary>
    public string? DownloadClient { get; init; }

    /// <summary>Gets the Indexer value reported by Radarr.</summary>
    public string? Indexer { get; init; }

    /// <summary>Gets the OutputPath value reported by Radarr.</summary>
    public string? OutputPath { get; init; }

    /// <summary>Gets the Quality value reported by Radarr.</summary>
    public RadarrQualityInfo? Quality { get; init; }

    /// <summary>Gets detailed download/import diagnostics.</summary>
    public IReadOnlyList<RadarrDownloadStatusMessage> StatusMessages { get => field ?? []; init; } = [];

    /// <summary>Gets related movie data when included by the server.</summary>
    public RadarrMovie? Movie { get; init; }

    /// <summary>Gets reported language identities.</summary>
    public IReadOnlyList<RadarrLanguage> Languages { get => field ?? []; init; }

    /// <summary>Gets matched custom formats when supplied.</summary>
    public IReadOnlyList<RadarrCustomFormat> CustomFormats { get => field ?? []; init; }

    /// <summary>Gets the reported custom-format score, including negative values.</summary>
    public int CustomFormatScore { get; init; }

    /// <summary>Gets the reported download protocol without restricting future values.</summary>
    public string? Protocol { get; init; }

    /// <summary>Gets when the queue entry was added.</summary>
    public DateTimeOffset? Added { get; init; }
}
