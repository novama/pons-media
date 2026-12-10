namespace Pons.Sonarr;

/// <summary>A Tag response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrTag
{
    /// <summary>Gets the Id value reported by Sonarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Label value reported by Sonarr.</summary>
    public string? Label { get; init; }
}
