namespace Pons.Radarr;

/// <summary>A QualityProfile response from Radarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrQualityProfile
{
    /// <summary>Gets the Id value reported by Radarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Name value reported by Radarr.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the UpgradeAllowed value reported by Radarr.</summary>
    public bool UpgradeAllowed { get; init; }

    /// <summary>Gets the Cutoff value reported by Radarr.</summary>
    public int Cutoff { get; init; }

    /// <summary>Gets the MinFormatScore value reported by Radarr.</summary>
    public int MinFormatScore { get; init; }

    /// <summary>Gets the CutoffFormatScore value reported by Radarr.</summary>
    public int CutoffFormatScore { get; init; }

    /// <summary>Gets the Items value reported by Radarr.</summary>
    public IReadOnlyList<RadarrQualityProfileItem> Items { get => field ?? []; init; } = [];

    /// <summary>Gets the minimum score improvement required for an upgrade.</summary>
    public int MinUpgradeFormatScore { get; init; }

    /// <summary>Gets custom-format score mappings, including negative scores.</summary>
    public IReadOnlyList<RadarrQualityProfileFormatItem> FormatItems { get => field ?? []; init; }

    /// <summary>Gets the profile language when supplied.</summary>
    public RadarrLanguage? Language { get; init; }
}
