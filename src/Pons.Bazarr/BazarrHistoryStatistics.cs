using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>Daily subtitle-history counts for movies and episodes.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrHistoryStatistics
{
    /// <summary>Gets episode-history counts.</summary>
    public IReadOnlyList<BazarrDailyHistoryCount> Series { get => field ?? []; init; }

    /// <summary>Gets movie-history counts.</summary>
    public IReadOnlyList<BazarrDailyHistoryCount> Movies { get => field ?? []; init; }

    /// <summary>Gets or sets provider response fields without named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
