namespace Pons.Radarr;

/// <summary>Filters and optional related records for unpaginated queue details.</summary>
/// <remarks>Omitted inclusion flags use server defaults. Do not mutate supplied collections during a request.</remarks>
public sealed record RadarrQueueDetailsQuery
{
    /// <summary>Gets an optional positive movie identifier.</summary>
    public int? MovieId { get; init; }

    /// <summary>Gets whether related movie data is included.</summary>
    public bool? IncludeMovie { get; init; }
}
