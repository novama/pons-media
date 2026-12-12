using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A Movie response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrMovie
{
    /// <summary>Gets the RadarrId value reported by Bazarr.</summary>
    public int RadarrId { get; init; }

    /// <summary>Gets the Title value reported by Bazarr.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the Overview value reported by Bazarr.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the Year value reported by Bazarr.</summary>
    public string? Year { get; init; }

    /// <summary>Gets the Path value reported by Bazarr.</summary>
    public string? Path { get; init; }

    /// <summary>Gets the ImdbId value reported by Bazarr.</summary>
    public string? ImdbId { get; init; }

    /// <summary>Gets the Monitored value reported by Bazarr.</summary>
    public bool Monitored { get; init; }

    /// <summary>Gets the ProfileId value reported by Bazarr.</summary>
    public int? ProfileId { get; init; }

    /// <summary>Gets the Subtitles value reported by Bazarr.</summary>
    public IReadOnlyList<BazarrSubtitle> Subtitles { get => field ?? []; init; } = [];

    /// <summary>Gets the MissingSubtitles value reported by Bazarr.</summary>
    [JsonPropertyName("missing_subtitles")]
    public IReadOnlyList<BazarrLanguage> MissingSubtitles { get => field ?? []; init; } = [];

    /// <summary>Gets the AudioLanguage value reported by Bazarr.</summary>
    [JsonPropertyName("audio_language")]
    public IReadOnlyList<BazarrLanguage> AudioLanguage { get => field ?? []; init; } = [];
}
