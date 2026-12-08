namespace Pons.Tmdb;

/// <summary>The genres of <c>genre/movie/list</c> or <c>genre/tv/list</c>.</summary>
public sealed record TmdbGenreList
{
    private readonly IReadOnlyList<TmdbGenre>? _genres;

    /// <summary>Gets the genres.</summary>
    public IReadOnlyList<TmdbGenre> Genres
    {
        get => _genres ?? [];
        init => _genres = value;
    }
}
