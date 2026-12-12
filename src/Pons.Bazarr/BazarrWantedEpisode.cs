using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A WantedEpisode response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrWantedEpisode
{
    /// <summary>Gets the SonarrEpisodeId value reported by Bazarr.</summary>
    public int SonarrEpisodeId { get; init; }

    /// <summary>Gets the SonarrSeriesId value reported by Bazarr.</summary>
    public int SonarrSeriesId { get; init; }

    /// <summary>Gets the SeriesTitle value reported by Bazarr.</summary>
    public string? SeriesTitle { get; init; }

    /// <summary>Gets the EpisodeTitle value reported by Bazarr.</summary>
    public string? EpisodeTitle { get; init; }

    /// <summary>Gets the EpisodeNumber value reported by Bazarr.</summary>
    [JsonPropertyName("episode_number")]
    public string? EpisodeNumber { get; init; }

    /// <summary>Gets the SceneName value reported by Bazarr.</summary>
    public string? SceneName { get; init; }

    /// <summary>Gets the MissingSubtitles value reported by Bazarr.</summary>
    [JsonPropertyName("missing_subtitles")]
    public IReadOnlyList<BazarrLanguage> MissingSubtitles { get => field ?? []; init; } = [];

    /// <summary>Gets the Tags value reported by Bazarr.</summary>
    public IReadOnlyList<string> Tags { get => field ?? []; init; } = [];
}
