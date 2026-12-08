namespace Pons.Tmdb;

/// <summary>The details of a season, with its episodes.</summary>
public sealed record TmdbSeason
{
    private readonly IReadOnlyList<TmdbEpisode>? _episodes;

    /// <summary>Gets the TMDB id of the season.</summary>
    public int Id { get; init; }

    /// <summary>Gets the name, such as <c>Season 5</c> or <c>Specials</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the season number; 0 for specials.</summary>
    public int SeasonNumber { get; init; }

    /// <summary>Gets the air date of its first episode, <c>yyyy-MM-dd</c>; empty when unknown.</summary>
    public string? AirDate { get; init; }

    /// <summary>Gets the synopsis in the requested language.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the path of the poster, for <see cref="TmdbImageConfiguration.ImageUrl" />.</summary>
    public string? PosterPath { get; init; }

    /// <summary>Gets the episodes, in order.</summary>
    public IReadOnlyList<TmdbEpisode> Episodes
    {
        get => _episodes ?? [];
        init => _episodes = value;
    }
}
