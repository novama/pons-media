namespace Pons.Radarr;

/// <summary>A RootFolder response from Radarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrRootFolder
{
    /// <summary>Gets the Id value reported by Radarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Path value reported by Radarr.</summary>
    public string? Path { get; init; }

    /// <summary>Gets the Accessible value reported by Radarr.</summary>
    public bool Accessible { get; init; }

    /// <summary>Gets the FreeSpace value reported by Radarr.</summary>
    public long? FreeSpace { get; init; }
}
