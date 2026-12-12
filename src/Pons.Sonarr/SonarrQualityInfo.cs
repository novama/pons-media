namespace Pons.Sonarr;

/// <summary>A QualityInfo response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrQualityInfo
{
    /// <summary>Gets the Quality value reported by Sonarr.</summary>
    public SonarrQuality? Quality { get; init; }

    /// <summary>Gets the Revision value reported by Sonarr.</summary>
    public SonarrQualityRevision? Revision { get; init; }
}
