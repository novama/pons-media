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

    /// <summary>Gets the ProfileId value reported by Bazarr.</summary>
    public int? ProfileId { get; init; }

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
