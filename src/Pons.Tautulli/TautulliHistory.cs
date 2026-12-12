using System.Text.Json.Serialization;

namespace Pons.Tautulli;

/// <summary>History data reported by Tautulli.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record TautulliHistory
{
    /// <summary>Gets the total number of history records.</summary>
    [JsonPropertyName("recordsTotal")]
    public int RecordsTotal { get; init; }

    /// <summary>Gets the number matching the filters.</summary>
    [JsonPropertyName("recordsFiltered")]
    public int RecordsFiltered { get; init; }

    /// <summary>Gets the server-formatted total viewing duration.</summary>
    [JsonPropertyName("total_duration")]
    public string? TotalDuration { get; init; }

    /// <summary>Gets the server-formatted filtered duration.</summary>
    [JsonPropertyName("filter_duration")]
    public string? FilterDuration { get; init; }

    /// <summary>Gets the requested history records.</summary>
    [JsonPropertyName("data")]
    public IReadOnlyList<TautulliHistoryItem> Data { get => field ?? []; init; } = [];
}
