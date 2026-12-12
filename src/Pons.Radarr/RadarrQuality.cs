namespace Pons.Radarr;

/// <summary>A Quality response from Radarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrQuality
{
    /// <summary>Gets the Id value reported by Radarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Name value reported by Radarr.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the Source value reported by Radarr.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the Resolution value reported by Radarr.</summary>
    public int Resolution { get; init; }
}
