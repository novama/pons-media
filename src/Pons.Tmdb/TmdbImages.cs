namespace Pons.Tmdb;

/// <summary>The images of a movie or series, in every language.</summary>
public sealed record TmdbImages
{
    private readonly IReadOnlyList<TmdbImage>? _posters;
    private readonly IReadOnlyList<TmdbImage>? _backdrops;
    private readonly IReadOnlyList<TmdbImage>? _logos;

    /// <summary>Gets the TMDB id of the movie or series.</summary>
    public int Id { get; init; }

    /// <summary>Gets the posters, best voted first.</summary>
    public IReadOnlyList<TmdbImage> Posters
    {
        get => _posters ?? [];
        init => _posters = value;
    }

    /// <summary>Gets the backdrops, best voted first.</summary>
    public IReadOnlyList<TmdbImage> Backdrops
    {
        get => _backdrops ?? [];
        init => _backdrops = value;
    }

    /// <summary>Gets the logos, best voted first.</summary>
    public IReadOnlyList<TmdbImage> Logos
    {
        get => _logos ?? [];
        init => _logos = value;
    }
}
