namespace Pons.Sonarr;

/// <summary>Season identity and monitoring state reported by Sonarr.</summary>
public sealed record SonarrSeriesSeason
{
    /// <summary>Gets the SeasonNumber value reported by Sonarr.</summary>
    public int SeasonNumber { get; init; }

    /// <summary>Gets the Monitored value reported by Sonarr.</summary>
    public bool Monitored { get; init; }
}
