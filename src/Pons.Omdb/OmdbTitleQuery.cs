namespace Pons.Omdb;

/// <summary>Selects the provider's single best title match; prefer search when identity is ambiguous.</summary>
public sealed record OmdbTitleQuery
{
    /// <summary>Gets the nonblank title.</summary>
    public required string Title { get; init; }

    /// <summary>Gets an optional movie or series filter.</summary>
    public OmdbMediaType? Type { get; init; }

    /// <summary>Gets the optional release year, from 1 through 9999.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the requested synopsis length; defaults to short.</summary>
    public OmdbPlot Plot { get; init; }
}
