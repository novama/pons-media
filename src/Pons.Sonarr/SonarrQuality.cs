namespace Pons.Sonarr;

/// <summary>A Quality response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrQuality
{
    /// <summary>Gets the Id value reported by Sonarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Name value reported by Sonarr.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the Source value reported by Sonarr.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the Resolution value reported by Sonarr.</summary>
    public int Resolution { get; init; }
}
