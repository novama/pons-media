namespace Pons.Sonarr;

/// <summary>A RootFolder response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrRootFolder
{
    /// <summary>Gets the Id value reported by Sonarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Path value reported by Sonarr.</summary>
    public string? Path { get; init; }

    /// <summary>Gets the Accessible value reported by Sonarr.</summary>
    public bool Accessible { get; init; }

    /// <summary>Gets the FreeSpace value reported by Sonarr.</summary>
    public long? FreeSpace { get; init; }
}
