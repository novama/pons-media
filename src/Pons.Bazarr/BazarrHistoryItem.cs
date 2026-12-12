using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A HistoryItem response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrHistoryItem
{
    /// <summary>Gets the Action value reported by Bazarr.</summary>
    public int Action { get; init; }

    /// <summary>Gets the RadarrId value reported by Bazarr.</summary>
    public int? RadarrId { get; init; }

    /// <summary>Gets the SonarrSeriesId value reported by Bazarr.</summary>
    public int? SonarrSeriesId { get; init; }

    /// <summary>Gets the SonarrEpisodeId value reported by Bazarr.</summary>
    public int? SonarrEpisodeId { get; init; }

    /// <summary>Gets the Title value reported by Bazarr.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the SeriesTitle value reported by Bazarr.</summary>
    public string? SeriesTitle { get; init; }

    /// <summary>Gets the EpisodeTitle value reported by Bazarr.</summary>
    public string? EpisodeTitle { get; init; }

    /// <summary>Gets the Timestamp value reported by Bazarr.</summary>
    public string? Timestamp { get; init; }

    /// <summary>Gets the Description value reported by Bazarr.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the Provider value reported by Bazarr.</summary>
    public string? Provider { get; init; }

    /// <summary>Gets the Score value reported by Bazarr.</summary>
    public string? Score { get; init; }

    /// <summary>Gets the SubtitlesPath value reported by Bazarr.</summary>
    [JsonPropertyName("subtitles_path")]
    public string? SubtitlesPath { get; init; }

    /// <summary>Gets the Language value reported by Bazarr.</summary>
    public BazarrLanguage? Language { get; init; }

    /// <summary>Gets the Blacklisted value reported by Bazarr.</summary>
    public bool Blacklisted { get; init; }

    /// <summary>Gets the Upgradable value reported by Bazarr.</summary>
    public bool Upgradable { get; init; }
}
