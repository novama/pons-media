using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A subtitle-history count for one server-local calendar date.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrDailyHistoryCount
{
    /// <summary>Gets the date in the Bazarr server timezone.</summary>
    public DateOnly Date { get; init; }

    /// <summary>Gets the number of matching history events.</summary>
    public int Count { get; init; }

    /// <summary>Gets or sets provider response fields without named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
