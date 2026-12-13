using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A Series response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrSeries
{
    /// <summary>Gets the SonarrSeriesId value reported by Bazarr.</summary>
    public int SonarrSeriesId { get; init; }

    /// <summary>Gets the TvdbId value reported by Bazarr.</summary>
    public int TvdbId { get; init; }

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

    /// <summary>Gets the Ended value reported by Bazarr.</summary>
    public bool Ended { get; init; }

    /// <summary>Gets the ProfileId value reported by Bazarr.</summary>
    public int? ProfileId { get; init; }

    /// <summary>Gets the EpisodeFileCount value reported by Bazarr.</summary>
    public int EpisodeFileCount { get; init; }

    /// <summary>Gets the EpisodeMissingCount value reported by Bazarr.</summary>
    public int EpisodeMissingCount { get; init; }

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
