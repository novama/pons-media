using System.Text.Json.Serialization;

namespace Pons.Radarr;

/// <summary>A Movie response from Radarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrMovie
{
    /// <summary>Gets the Id value reported by Radarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the last recorded indexer search time, when supplied.</summary>
    public DateTimeOffset? LastSearchTime { get; init; }

    /// <summary>Gets the server's availability decision. Null means unspecified.</summary>
    public bool? IsAvailable { get; init; }

    /// <summary>Gets the server's release date for minimum availability, which may be estimated.</summary>
    public DateTimeOffset? ReleaseDate { get; init; }

    /// <summary>Gets the Title value reported by Radarr.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the OriginalTitle value reported by Radarr.</summary>
    public string? OriginalTitle { get; init; }

    /// <summary>Gets the SortTitle value reported by Radarr.</summary>
    public string? SortTitle { get; init; }

    /// <summary>Gets the Overview value reported by Radarr.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the Year value reported by Radarr.</summary>
    public int Year { get; init; }

    /// <summary>Gets the Path value reported by Radarr.</summary>
    public string? Path { get; init; }

    /// <summary>Gets the QualityProfileId value reported by Radarr.</summary>
    public int QualityProfileId { get; init; }

    /// <summary>Gets the HasFile value reported by Radarr.</summary>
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

    /// <summary>Gets the Status value reported by Radarr.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the MinimumAvailability value reported by Radarr.</summary>
    public string? MinimumAvailability { get; init; }

    /// <summary>Gets the ImdbId value reported by Radarr.</summary>
    public string? ImdbId { get; init; }

    /// <summary>Gets the TmdbId value reported by Radarr.</summary>
    public int TmdbId { get; init; }

    /// <summary>Gets the Runtime value reported by Radarr.</summary>
    public int Runtime { get; init; }

    /// <summary>Gets the SizeOnDisk value reported by Radarr.</summary>
    public long SizeOnDisk { get; init; }

    /// <summary>Gets the Added value reported by Radarr.</summary>
    public DateTimeOffset? Added { get; init; }

    /// <summary>Gets the Genres value reported by Radarr.</summary>
    public IReadOnlyList<string> Genres { get => field ?? []; init; } = [];

    /// <summary>Gets the Tags value reported by Radarr.</summary>
    public IReadOnlyList<int> Tags { get => field ?? []; init; } = [];

    /// <summary>Gets the embedded file details when included by the server.</summary>
    public RadarrMovieFile? MovieFile { get; init; }

    /// <summary>Gets the cinema release date when supplied.</summary>
    public DateTimeOffset? InCinemas { get; init; }

    /// <summary>Gets the digital release date when supplied.</summary>
    public DateTimeOffset? DigitalRelease { get; init; }

    /// <summary>Gets the physical release date when supplied.</summary>
    public DateTimeOffset? PhysicalRelease { get; init; }
}
