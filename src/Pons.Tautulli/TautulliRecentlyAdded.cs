using System.Text.Json.Serialization;

namespace Pons.Tautulli;

/// <summary>RecentlyAdded data reported by Tautulli.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record TautulliRecentlyAdded
{
    /// <summary>Gets the requested recently added items.</summary>
    [JsonPropertyName("recently_added")]
    public IReadOnlyList<TautulliMediaItem> Items { get => field ?? []; init; } = [];
}
