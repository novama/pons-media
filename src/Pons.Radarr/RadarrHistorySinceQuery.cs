namespace Pons.Radarr;

/// <summary>An explicit inclusive lower bound and optional filters for history reads.</summary>
/// <remarks>The timestamp is sent in UTC. The caller owns checkpoints and event-id deduplication.</remarks>
public sealed record RadarrHistorySinceQuery
{
    /// <summary>Gets the inclusive timestamp; the server returns events with Date greater than or equal to it.</summary>
    public required DateTimeOffset Date { get; init; }

    /// <summary>Gets an optional nonnegative server event code; zero is valid.</summary>
    public int? EventType { get; init; }

    /// <summary>Gets whether related movie data is included.</summary>
    public bool? IncludeMovie { get; init; }
}
