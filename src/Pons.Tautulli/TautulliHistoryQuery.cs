namespace Pons.Tautulli;

/// <summary>Filters and zero-based paging for playback history.</summary>
/// <remarks>Immutable after initialization and safe to reuse across calls. Null filters are omitted.</remarks>
public sealed record TautulliHistoryQuery
{
    /// <summary>Gets the zero-based record offset.</summary>
    public int Start { get; init; }

    /// <summary>Gets the positive page length. Defaults to 50; unbounded requests are not exposed.</summary>
    public int Length { get; init; } = 50;

    /// <summary>Gets an optional Plex user identifier.</summary>
    public string? UserId { get; init; }

    /// <summary>Gets an optional Plex library identifier.</summary>
    public string? SectionId { get; init; }

    /// <summary>Gets an optional Plex media identifier.</summary>
    public string? RatingKey { get; init; }

    /// <summary>Gets optional text to search within history.</summary>
    public string? Search { get; init; }

    /// <summary>Gets an optional server-defined media type, such as movie or episode.</summary>
    public string? MediaType { get; init; }

    /// <summary>Gets whether current activity is included alongside completed history. Defaults to false.</summary>
    public bool IncludeActivity { get; init; }

    /// <summary>Gets whether playback events are grouped; null uses the server's setting.</summary>
    public bool? Grouping { get; init; }
}
