namespace Pons.OpenSubtitles;

/// <summary>A season of a series in <c>GET /features</c>.</summary>
public sealed record FeatureSeason
{
    private readonly IReadOnlyList<FeatureEpisode>? _episodes;

    /// <summary>Gets the season number; 0 for specials.</summary>
    public int SeasonNumber { get; init; }

    /// <summary>Gets the episodes.</summary>
    public IReadOnlyList<FeatureEpisode> Episodes
    {
        get => _episodes ?? [];
        init => _episodes = value;
    }
}
