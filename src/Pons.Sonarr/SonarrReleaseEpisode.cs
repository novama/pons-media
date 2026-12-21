namespace Pons.Sonarr;

/// <summary>An episode that Sonarr matched to a release.</summary>
public sealed record SonarrReleaseEpisode
{
    /// <summary>Gets the Id value reported by Sonarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the SeasonNumber value reported by Sonarr.</summary>
    public int SeasonNumber { get; init; }

    /// <summary>Gets the EpisodeNumber value reported by Sonarr.</summary>
    public int EpisodeNumber { get; init; }

    /// <summary>Gets the Title value reported by Sonarr.</summary>
    public string? Title { get; init; }
}
