namespace Pons.Seerr;

/// <summary>Explicit catalog query parameters for Seerr.</summary>
/// <remarks>Do not mutate supplied collections during a call. Omitted optional values retain server defaults.</remarks>
public sealed record SeerrCatalogQuery
{
    /// <summary>Gets the Page parameter.</summary>
    public int Page { get; init; } = 1;

    /// <summary>Gets the Language parameter.</summary>
    public string? Language { get; init; }
}
