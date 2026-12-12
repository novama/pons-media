namespace Pons.Sonarr;

/// <summary>Filters and optional related records for unpaginated queue details.</summary>
/// <remarks>Omitted inclusion flags use server defaults. Do not mutate supplied collections during a request.</remarks>
public sealed record SonarrQueueDetailsQuery
{
    /// <summary>Gets an optional positive series identifier; it cannot be combined with EpisodeIds.</summary>
    public int? SeriesId { get; init; }

    /// <summary>Gets positive episode identifiers; empty means no episode filter.</summary>
    public IReadOnlyList<int> EpisodeIds { get => field ?? []; init; }

    /// <summary>Gets whether related series data is included.</summary>
    public bool? IncludeSeries { get; init; }

    /// <summary>Gets whether related episode data is included.</summary>
    public bool? IncludeEpisode { get; init; }
}
