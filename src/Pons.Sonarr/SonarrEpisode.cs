using System.Text.Json.Serialization;

namespace Pons.Sonarr;

/// <summary>A Episode response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrEpisode
{
    /// <summary>Gets the Id value reported by Sonarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the last recorded indexer search time, when supplied.</summary>
    public DateTimeOffset? LastSearchTime { get; init; }

    /// <summary>Gets the SeriesId value reported by Sonarr.</summary>
    public int SeriesId { get; init; }

    /// <summary>Gets the TvdbId value reported by Sonarr.</summary>
    public int TvdbId { get; init; }

    /// <summary>Gets the EpisodeFileId value reported by Sonarr.</summary>
    public int EpisodeFileId { get; init; }

    /// <summary>Gets the SeasonNumber value reported by Sonarr.</summary>
    public int SeasonNumber { get; init; }

    /// <summary>Gets the EpisodeNumber value reported by Sonarr.</summary>
    public int EpisodeNumber { get; init; }

    /// <summary>Gets the Title value reported by Sonarr.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the Overview value reported by Sonarr.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the AirDate value reported by Sonarr.</summary>
    public string? AirDate { get; init; }

    /// <summary>Gets the AirDateUtc value reported by Sonarr.</summary>
    public DateTimeOffset? AirDateUtc { get; init; }

    /// <summary>Gets the HasFile value reported by Sonarr.</summary>
    public bool HasFile { get; init; }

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

    /// <summary>Gets the AbsoluteEpisodeNumber value reported by Sonarr.</summary>
    public int? AbsoluteEpisodeNumber { get; init; }

    /// <summary>Gets the embedded file details when included by the server.</summary>
    public SonarrEpisodeFile? EpisodeFile { get; init; }

    /// <summary>Gets related series data when requested.</summary>
    public SonarrSeries? Series { get; init; }

    /// <summary>Gets artwork when requested.</summary>
    public IReadOnlyList<SonarrImage> Images { get => field ?? []; init; }
}
