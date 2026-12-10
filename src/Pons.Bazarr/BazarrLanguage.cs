namespace Pons.Bazarr;

/// <summary>A Language response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrLanguage
{
    /// <summary>Gets the Name value reported by Bazarr.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the Code2 value reported by Bazarr.</summary>
    public string? Code2 { get; init; }

    /// <summary>Gets the Code3 value reported by Bazarr.</summary>
    public string? Code3 { get; init; }

    /// <summary>Gets the Forced value reported by Bazarr.</summary>
    public bool Forced { get; init; }

    /// <summary>Gets the Hi value reported by Bazarr.</summary>
    public bool Hi { get; init; }
}
