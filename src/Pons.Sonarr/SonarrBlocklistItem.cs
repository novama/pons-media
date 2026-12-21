namespace Pons.Sonarr;

/// <summary>An individual blocklist entry reported by Sonarr.</summary>
public sealed record SonarrBlocklistItem
{
    /// <summary>Gets the Id value reported by Sonarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the SeriesId value reported by Sonarr.</summary>
    public int SeriesId { get; init; }

    /// <summary>Gets the EpisodeIds values reported by Sonarr.</summary>
    public IReadOnlyList<int> EpisodeIds { get => field ?? []; init; } = [];

    /// <summary>Gets the SourceTitle value reported by Sonarr.</summary>
    public string? SourceTitle { get; init; }

    /// <summary>Gets the Protocol value reported by Sonarr.</summary>
    public string? Protocol { get; init; }

    /// <summary>Gets the Indexer value reported by Sonarr.</summary>
    public string? Indexer { get; init; }

    /// <summary>Gets the Message value reported by Sonarr.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the Date value reported by Sonarr.</summary>
    public DateTimeOffset? Date { get; init; }

    /// <summary>Gets the Quality value reported by Sonarr.</summary>
    public SonarrQualityInfo? Quality { get; init; }
}
