namespace Pons.Radarr;

/// <summary>Radarr's grab and failure history for a matching release.</summary>
public sealed record RadarrReleaseHistory
{
    /// <summary>Gets the recorded grab time, when supplied.</summary>
    public DateTimeOffset? Grabbed { get; init; }

    /// <summary>Gets the recorded failure time, when supplied.</summary>
    public DateTimeOffset? Failed { get; init; }
}
