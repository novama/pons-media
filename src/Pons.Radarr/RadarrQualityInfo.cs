namespace Pons.Radarr;

/// <summary>A QualityInfo response from Radarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrQualityInfo
{
    /// <summary>Gets the Quality value reported by Radarr.</summary>
    public RadarrQuality? Quality { get; init; }

    /// <summary>Gets the Revision value reported by Radarr.</summary>
    public RadarrQualityRevision? Revision { get; init; }
}
