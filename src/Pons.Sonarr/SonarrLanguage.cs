namespace Pons.Sonarr;

/// <summary>Language data reported by Sonarr.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record SonarrLanguage
{
    /// <summary>Gets the language identifier.</summary>
    public int Id { get; init; }

    /// <summary>Gets the language name.</summary>
    public string? Name { get; init; }
}
