namespace Pons.Radarr;

/// <summary>A QualityProfileItem response from Radarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrQualityProfileItem
{
    /// <summary>Gets the Id value reported by Radarr.</summary>
    public int? Id { get; init; }

    /// <summary>Gets the Name value reported by Radarr.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the Allowed value reported by Radarr.</summary>
    public bool Allowed { get; init; }

    /// <summary>Gets the Quality value reported by Radarr.</summary>
    public RadarrQuality? Quality { get; init; }

    /// <summary>Gets the Items value reported by Radarr.</summary>
    public IReadOnlyList<RadarrQualityProfileItem> Items { get => field ?? []; init; } = [];
}
