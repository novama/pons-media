namespace Pons.Sonarr;

/// <summary>A QualityRevision response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrQualityRevision
{
    /// <summary>Gets the Version value reported by Sonarr.</summary>
    public int Version { get; init; }

    /// <summary>Gets the Real value reported by Sonarr.</summary>
    public int Real { get; init; }

    /// <summary>Gets the IsRepack value reported by Sonarr.</summary>
    public bool IsRepack { get; init; }
}
