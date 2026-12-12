namespace Pons.Bazarr;

/// <summary>A LanguageProfile response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrLanguageProfile
{
    /// <summary>Gets the ProfileId value reported by Bazarr.</summary>
    public int ProfileId { get; init; }

    /// <summary>Gets the Name value reported by Bazarr.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the Cutoff value reported by Bazarr.</summary>
    public int? Cutoff { get; init; }

    /// <summary>Gets the Items value reported by Bazarr.</summary>
    public IReadOnlyList<BazarrLanguageProfileItem> Items { get => field ?? []; init; } = [];

    /// <summary>Gets the MustContain value reported by Bazarr.</summary>
    public IReadOnlyList<string> MustContain { get => field ?? []; init; } = [];

    /// <summary>Gets the MustNotContain value reported by Bazarr.</summary>
    public IReadOnlyList<string> MustNotContain { get => field ?? []; init; } = [];

    /// <summary>Gets the OriginalFormat value reported by Bazarr.</summary>
    public int? OriginalFormat { get; init; }

    /// <summary>Gets the Tag value reported by Bazarr.</summary>
    public string? Tag { get; init; }
}
