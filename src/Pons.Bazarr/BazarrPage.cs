namespace Pons.Bazarr;

/// <summary>A Page response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrPage<T>
{
    /// <summary>Gets the Data value reported by Bazarr.</summary>
    public IReadOnlyList<T> Data { get => field ?? []; init; } = [];

    /// <summary>Gets the Total value reported by Bazarr.</summary>
    public int Total { get; init; }
}
