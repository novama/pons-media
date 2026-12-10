namespace Pons.Sonarr;

/// <summary>A QualityProfileItem response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrQualityProfileItem
{
    /// <summary>Gets the Id value reported by Sonarr.</summary>
    public int? Id { get; init; }

    /// <summary>Gets the Name value reported by Sonarr.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the Allowed value reported by Sonarr.</summary>
    public bool Allowed { get; init; }

    /// <summary>Gets the Quality value reported by Sonarr.</summary>
    public SonarrQuality? Quality { get; init; }

    /// <summary>Gets the Items value reported by Sonarr.</summary>
    public IReadOnlyList<SonarrQualityProfileItem> Items { get => field ?? []; init; } = [];
}
