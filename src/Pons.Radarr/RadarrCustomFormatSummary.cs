namespace Pons.Radarr;

/// <summary>CustomFormatSummary data reported by Radarr.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record RadarrCustomFormatSummary
{
    /// <summary>Gets the custom-format identifier.</summary>
    public int Id { get; init; }

    /// <summary>Gets the custom-format name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets whether the custom format is included when renaming.</summary>
    public bool IncludeCustomFormatWhenRenaming { get; init; }
}
