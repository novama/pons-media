namespace Pons.Bazarr;

/// <summary>ProviderStatus data reported by Bazarr.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record BazarrProviderStatus
{
    /// <summary>Gets the provider name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the provider status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the server-formatted retry time or placeholder.</summary>
    public string? Retry { get; init; }
}
