namespace Pons.Seerr;

/// <summary>Explicit user query parameters for Seerr.</summary>
/// <remarks>Do not mutate supplied collections during a call. Omitted optional values retain server defaults.</remarks>
public sealed record SeerrUserQuery
{
    /// <summary>Gets the positive page size.</summary>
    public int Take { get; init; } = 20;

    /// <summary>Gets the nonnegative record offset.</summary>
    public int Skip { get; init; }

    /// <summary>Gets the Sort parameter.</summary>
    public string? Sort { get; init; }

    /// <summary>Gets the SortDirection parameter.</summary>
    public string? SortDirection { get; init; }

    /// <summary>Gets the optional user search text.</summary>
    public string? Search { get; init; }
}
