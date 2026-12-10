namespace Pons.Radarr;

/// <summary>A QualityRevision response from Radarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrQualityRevision
{
    /// <summary>Gets the Version value reported by Radarr.</summary>
    public int Version { get; init; }

    /// <summary>Gets the Real value reported by Radarr.</summary>
    public int Real { get; init; }

    /// <summary>Gets the IsRepack value reported by Radarr.</summary>
    public bool IsRepack { get; init; }
}
