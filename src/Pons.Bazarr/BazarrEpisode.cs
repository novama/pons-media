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

    /// <summary>Gets the compatibility boolean value; use MonitoredState to distinguish unknown from false.</summary>
    [JsonIgnore]
    public bool Monitored
    {
        get => MonitoredState.GetValueOrDefault();
        init => MonitoredState = value;
    }

    /// <summary>Gets the explicit provider value; omitted/null values remain unknown.</summary>
    [JsonPropertyName("monitored")]
    public bool? MonitoredState { get; init; }

    /// <summary>Gets whether the provider supplied a non-null Monitored value.</summary>
    [JsonIgnore]
    public bool HasMonitoredValue => MonitoredState.HasValue;

    /// <summary>Gets the Subtitles value reported by Bazarr.</summary>
    public IReadOnlyList<BazarrSubtitle> Subtitles
    {
        get => field ?? [];
        init
        {
            field = value;
            HasSubtitlesValue = value is not null;
        }
    } = [];

    /// <summary>Gets whether Subtitles was supplied as a non-null list, including an empty list.</summary>
    [JsonIgnore]
    public bool HasSubtitlesValue { get; private init; }

    /// <summary>Gets the MissingSubtitles value reported by Bazarr.</summary>
    [JsonPropertyName("missing_subtitles")]
    public IReadOnlyList<BazarrLanguage> MissingSubtitles
    {
        get => field ?? [];
        init
        {
            field = value;
            HasMissingSubtitlesValue = value is not null;
        }
    } = [];

    /// <summary>Gets whether MissingSubtitles was supplied as a non-null list, including an empty list.</summary>
    [JsonIgnore]
    public bool HasMissingSubtitlesValue { get; private init; }

    /// <summary>Gets the AudioLanguage value reported by Bazarr.</summary>
    [JsonPropertyName("audio_language")]
    public IReadOnlyList<BazarrLanguage> AudioLanguage
    {
        get => field ?? [];
        init
        {
            field = value;
            HasAudioLanguageValue = value is not null;
        }
    } = [];

    /// <summary>Gets whether AudioLanguage was supplied as a non-null list, including an empty list.</summary>
    [JsonIgnore]
    public bool HasAudioLanguageValue { get; private init; }
}
