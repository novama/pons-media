using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A Episode response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrEpisode
{
    /// <summary>Gets the SonarrEpisodeId value reported by Bazarr.</summary>
    public int SonarrEpisodeId { get; init; }

    /// <summary>Gets the SonarrSeriesId value reported by Bazarr.</summary>
    public int SonarrSeriesId { get; init; }

    /// <summary>Gets the Title value reported by Bazarr.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the Path value reported by Bazarr.</summary>
    public string? Path { get; init; }

    /// <summary>Gets the Season value reported by Bazarr.</summary>
    public int Season { get; init; }

    /// <summary>Gets the Episode value reported by Bazarr.</summary>
    public int Episode { get; init; }

    /// <summary>Gets the Monitored value reported by Bazarr.</summary>
    public bool Monitored { get; init; }

    /// <summary>Gets the Subtitles value reported by Bazarr.</summary>
    public IReadOnlyList<BazarrSubtitle> Subtitles { get => field ?? []; init; } = [];

    /// <summary>Gets the MissingSubtitles value reported by Bazarr.</summary>
    [JsonPropertyName("missing_subtitles")]
    public IReadOnlyList<BazarrLanguage> MissingSubtitles { get => field ?? []; init; } = [];

    /// <summary>Gets the AudioLanguage value reported by Bazarr.</summary>
    [JsonPropertyName("audio_language")]
    public IReadOnlyList<BazarrLanguage> AudioLanguage { get => field ?? []; init; } = [];
}
