namespace Pons.Sonarr;

/// <summary>A QualityProfile response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrQualityProfile
{
    /// <summary>Gets the Id value reported by Sonarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Name value reported by Sonarr.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the UpgradeAllowed value reported by Sonarr.</summary>
    public bool UpgradeAllowed { get; init; }

    /// <summary>Gets the Cutoff value reported by Sonarr.</summary>
    public int Cutoff { get; init; }

    /// <summary>Gets the MinFormatScore value reported by Sonarr.</summary>
    public int MinFormatScore { get; init; }

    /// <summary>Gets the CutoffFormatScore value reported by Sonarr.</summary>
    public int CutoffFormatScore { get; init; }

    /// <summary>Gets the Items value reported by Sonarr.</summary>
    public IReadOnlyList<SonarrQualityProfileItem> Items { get => field ?? []; init; } = [];
}
