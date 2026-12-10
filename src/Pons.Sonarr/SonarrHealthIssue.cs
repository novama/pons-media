namespace Pons.Sonarr;

/// <summary>A HealthIssue response from Sonarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record SonarrHealthIssue
{
    /// <summary>Gets the Id value reported by Sonarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Source value reported by Sonarr.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the Type value reported by Sonarr.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the Message value reported by Sonarr.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the WikiUrl value reported by Sonarr.</summary>
    public string? WikiUrl { get; init; }
}
