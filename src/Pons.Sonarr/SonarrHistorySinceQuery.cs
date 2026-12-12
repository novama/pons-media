namespace Pons.Sonarr;

/// <summary>An explicit inclusive lower bound and optional filters for history reads.</summary>
/// <remarks>The timestamp is sent in UTC. The caller owns checkpoints and event-id deduplication.</remarks>
public sealed record SonarrHistorySinceQuery
{
    /// <summary>Gets the inclusive timestamp; the server returns events with Date greater than or equal to it.</summary>
    public required DateTimeOffset Date { get; init; }

    /// <summary>Gets an optional nonnegative server event code; zero is valid.</summary>
    public int? EventType { get; init; }

    /// <summary>Gets whether related series data is included.</summary>
    public bool? IncludeSeries { get; init; }

    /// <summary>Gets whether related episode data is included.</summary>
    public bool? IncludeEpisode { get; init; }
}
