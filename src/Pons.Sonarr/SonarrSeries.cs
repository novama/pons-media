using System.Text.Json.Serialization;

namespace Pons.Sonarr;

/// <summary>A Series response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrSeries
{
    /// <summary>Gets the Id value reported by Sonarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets statistics when supplied by Sonarr. Null means unavailable.</summary>
    public SonarrSeriesStatistics? Statistics { get; init; }

    /// <summary>Gets the Title value reported by Sonarr.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the SortTitle value reported by Sonarr.</summary>
    public string? SortTitle { get; init; }

    /// <summary>Gets the Overview value reported by Sonarr.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the Year value reported by Sonarr.</summary>
    public int Year { get; init; }

    /// <summary>Gets the Path value reported by Sonarr.</summary>
    public string? Path { get; init; }

    /// <summary>Gets the QualityProfileId value reported by Sonarr.</summary>
    public int QualityProfileId { get; init; }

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

    /// <summary>Gets the Ended value reported by Sonarr.</summary>
    public bool Ended { get; init; }

    /// <summary>Gets the SeasonFolder value reported by Sonarr.</summary>
    public bool SeasonFolder { get; init; }

    /// <summary>Gets the Status value reported by Sonarr.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the SeriesType value reported by Sonarr.</summary>
    public string? SeriesType { get; init; }

    /// <summary>Gets the ImdbId value reported by Sonarr.</summary>
    public string? ImdbId { get; init; }

    /// <summary>Gets the TvdbId value reported by Sonarr.</summary>
    public int TvdbId { get; init; }

    /// <summary>Gets the TmdbId value reported by Sonarr.</summary>
    public int TmdbId { get; init; }

    /// <summary>Gets the Runtime value reported by Sonarr.</summary>
    public int Runtime { get; init; }

    /// <summary>Gets the Added value reported by Sonarr.</summary>
    public DateTimeOffset? Added { get; init; }

    /// <summary>Gets the Genres value reported by Sonarr.</summary>
    public IReadOnlyList<string> Genres { get => field ?? []; init; } = [];

    /// <summary>Gets the Tags value reported by Sonarr.</summary>
    public IReadOnlyList<int> Tags { get => field ?? []; init; } = [];

    /// <summary>Gets the season numbers and monitoring states reported by Sonarr.</summary>
    public IReadOnlyList<SonarrSeriesSeason> Seasons { get => field ?? []; init; } = [];
}
