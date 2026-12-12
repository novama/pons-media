namespace Pons.Radarr;

/// <summary>Language data reported by Radarr.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record RadarrLanguage
{
    /// <summary>Gets the language identifier.</summary>
    public int Id { get; init; }

    /// <summary>Gets the language name.</summary>
    public string? Name { get; init; }
}
