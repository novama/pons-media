namespace Pons.Tmdb;

/// <summary>The details of one episode.</summary>
public sealed record TmdbEpisode
{
    /// <summary>Gets the TMDB id of the episode.</summary>
    public int Id { get; init; }

    /// <summary>Gets the episode title in the requested language.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the synopsis in the requested language.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the season number.</summary>
    public int SeasonNumber { get; init; }

    /// <summary>Gets the episode number within its season.</summary>
    public int EpisodeNumber { get; init; }

    /// <summary>Gets the air date, <c>yyyy-MM-dd</c>; empty when unknown.</summary>
    public string? AirDate { get; init; }

    /// <summary>Gets the running time in minutes, when known.</summary>
    public int? Runtime { get; init; }

    /// <summary>Gets the path of a still from the episode, for <see cref="TmdbImageConfiguration.ImageUrl" />.</summary>
    public string? StillPath { get; init; }

    /// <summary>Gets the average vote, from 0 to 10.</summary>
    public double VoteAverage { get; init; }

    /// <summary>Gets the number of votes.</summary>
    public int VoteCount { get; init; }
}
