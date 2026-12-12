namespace Pons.Radarr;

/// <summary>A Tag response from Radarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrTag
{
    /// <summary>Gets the Id value reported by Radarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Label value reported by Radarr.</summary>
    public string? Label { get; init; }
}
