namespace Pons.Omdb;

/// <summary>A rating in the source's original scale.</summary>
public sealed record OmdbRating
{
    /// <summary>Gets the rating source.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the rating text, such as a fraction or percentage; no scale is inferred.</summary>
    public string? Value { get; init; }
}
