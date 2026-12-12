using System.Text.Json.Serialization;

namespace Pons.Tautulli;

/// <summary>WatchTimeStats data reported by Tautulli.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record TautulliWatchTimeStats
{
    /// <summary>Gets the lookback in days; zero means all time.</summary>
    [JsonPropertyName("query_days")]
    public int QueryDays { get; init; }

    /// <summary>Gets the total playback count.</summary>
    [JsonPropertyName("total_plays")]
    public long TotalPlays { get; init; }

    /// <summary>Gets the cumulative watch time in seconds.</summary>
    [JsonPropertyName("total_time")]
    public long TotalTimeSeconds { get; init; }
}
