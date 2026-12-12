namespace Pons.Sonarr;

/// <summary>Optional date, monitoring and tag filters for calendar reads.</summary>
/// <remarks>Omitted values use server defaults. Do not mutate supplied tags during a request.</remarks>
public sealed record SonarrCalendarQuery
{
    /// <summary>Gets the range start as an ISO 8601 timestamp.</summary>
    public DateTimeOffset? Start { get; init; }

    /// <summary>Gets the range end; it must not precede Start.</summary>
    public DateTimeOffset? End { get; init; }

    /// <summary>Gets whether unmonitored media is included.</summary>
    public bool? IncludeUnmonitored { get; init; }

    /// <summary>Gets tag labels or identifiers accepted by the server; commas inside a tag are rejected.</summary>
    public IReadOnlyList<string> Tags { get => field ?? []; init; }

    /// <summary>Gets whether related series data is included.</summary>
    public bool? IncludeSeries { get; init; }

    /// <summary>Gets whether related episode-file data is included.</summary>
    public bool? IncludeEpisodeFile { get; init; }

    /// <summary>Gets whether episode artwork is included.</summary>
    public bool? IncludeEpisodeImages { get; init; }
}
