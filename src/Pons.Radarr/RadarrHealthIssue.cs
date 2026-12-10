namespace Pons.Radarr;

/// <summary>A HealthIssue response from Radarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record RadarrHealthIssue
{
    /// <summary>Gets the Id value reported by Radarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Source value reported by Radarr.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the Type value reported by Radarr.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the Message value reported by Radarr.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the WikiUrl value reported by Radarr.</summary>
    public string? WikiUrl { get; init; }
}
