using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A WantedMovie response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrWantedMovie
{
    /// <summary>Gets the RadarrId value reported by Bazarr.</summary>
    public int RadarrId { get; init; }

    /// <summary>Gets the Title value reported by Bazarr.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the SceneName value reported by Bazarr.</summary>
    public string? SceneName { get; init; }

    /// <summary>Gets the MissingSubtitles value reported by Bazarr.</summary>
    [JsonPropertyName("missing_subtitles")]
    public IReadOnlyList<BazarrLanguage> MissingSubtitles { get => field ?? []; init; } = [];

    /// <summary>Gets the Tags value reported by Bazarr.</summary>
    public IReadOnlyList<string> Tags { get => field ?? []; init; } = [];
}
