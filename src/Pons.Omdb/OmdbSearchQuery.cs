namespace Pons.Omdb;

/// <summary>A paginated title search; matching and ranking belong to OMDb.</summary>
public sealed record OmdbSearchQuery
{
    /// <summary>Gets the nonblank title to search.</summary>
    public required string Title { get; init; }

    /// <summary>Gets an optional movie or series filter; null omits the provider filter.</summary>
    public OmdbMediaType? Type { get; init; }

    /// <summary>Gets the optional release year, from 1 through 9999.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the requested page, from 1 through 100. No other page is fetched automatically.</summary>
    public int Page { get; init; } = 1;
}
