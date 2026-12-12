namespace Pons.Seerr;

/// <summary>Explicit trending query parameters for Seerr.</summary>
/// <remarks>Do not mutate supplied collections during a call. Omitted optional values retain server defaults.</remarks>
public sealed record SeerrTrendingQuery
{
    /// <summary>Gets the Page parameter.</summary>
    public int Page { get; init; } = 1;

    /// <summary>Gets the Language parameter.</summary>
    public string? Language { get; init; }

    /// <summary>Gets the media type (movie or tv for mutations).</summary>
    public string? MediaType { get; init; }

    /// <summary>Gets the TimeWindow parameter.</summary>
    public string? TimeWindow { get; init; }
}
