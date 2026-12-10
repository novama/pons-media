using System.Text.Json.Serialization;

namespace Pons.Tautulli;

/// <summary>Activity data reported by Tautulli.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record TautulliActivity
{
    /// <summary>Gets the number of active streams.</summary>
    [JsonPropertyName("stream_count")]
    public int StreamCount { get; init; }

    /// <summary>Gets the number of direct-play streams.</summary>
    [JsonPropertyName("stream_count_direct_play")]
    public int DirectPlayCount { get; init; }

    /// <summary>Gets the number of direct streams.</summary>
    [JsonPropertyName("stream_count_direct_stream")]
    public int DirectStreamCount { get; init; }

    /// <summary>Gets the number of transcoded streams.</summary>
    [JsonPropertyName("stream_count_transcode")]
    public int TranscodeCount { get; init; }

    /// <summary>Gets the total bandwidth reported by the server.</summary>
    [JsonPropertyName("total_bandwidth")]
    public long TotalBandwidth { get; init; }

    /// <summary>Gets the LAN bandwidth reported by the server.</summary>
    [JsonPropertyName("lan_bandwidth")]
    public long LanBandwidth { get; init; }

    /// <summary>Gets the WAN bandwidth reported by the server.</summary>
    [JsonPropertyName("wan_bandwidth")]
    public long WanBandwidth { get; init; }

    /// <summary>Gets the active playback sessions.</summary>
    [JsonPropertyName("sessions")]
    public IReadOnlyList<TautulliSession> Sessions { get => field ?? []; init; } = [];
}
