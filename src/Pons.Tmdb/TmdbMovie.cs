namespace Pons.Tmdb;

/// <summary>The details of a movie.</summary>
public sealed record TmdbMovie
{
    private readonly string? _title;
    private readonly IReadOnlyList<TmdbGenre>? _genres;

    /// <summary>Gets the TMDB id.</summary>
    public int Id { get; init; }

    /// <summary>Gets the title in the requested language.</summary>
    public string Title
    {
        get => _title ?? "";
        init => _title = value;
    }

    /// <summary>Gets the title in the original language.</summary>
    public string? OriginalTitle { get; init; }

    /// <summary>Gets the original language, an ISO 639-1 code such as <c>en</c>.</summary>
    public string? OriginalLanguage { get; init; }

    /// <summary>Gets the synopsis in the requested language; empty when TMDB has none.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the tagline in the requested language.</summary>
    public string? Tagline { get; init; }

    /// <summary>Gets the primary release date, <c>yyyy-MM-dd</c>; empty when unknown.</summary>
    public string? ReleaseDate { get; init; }

    /// <summary>Gets the running time in minutes; 0 or <see langword="null" /> when unknown.</summary>
    public int? Runtime { get; init; }

    /// <summary>Gets the production status, such as <c>Released</c>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the IMDb id.</summary>
    public string? ImdbId { get; init; }

    /// <summary>Gets the genres.</summary>
    public IReadOnlyList<TmdbGenre> Genres
    {
        get => _genres ?? [];
        init => _genres = value;
    }

    /// <summary>Gets the collection the movie belongs to, if any.</summary>
    public TmdbCollectionSummary? BelongsToCollection { get; init; }

    /// <summary>Gets the path of the poster, for <see cref="TmdbImageConfiguration.ImageUrl" />.</summary>
    public string? PosterPath { get; init; }

    /// <summary>Gets the path of the backdrop, for <see cref="TmdbImageConfiguration.ImageUrl" />.</summary>
    public string? BackdropPath { get; init; }

    /// <summary>Gets the average vote, from 0 to 10.</summary>
    public double VoteAverage { get; init; }

    /// <summary>Gets the number of votes.</summary>
    public int VoteCount { get; init; }

    /// <summary>Gets the ids in other catalogs.</summary>
    public TmdbExternalIds? ExternalIds { get; init; }

    /// <summary>Gets the cast and crew, when asked with <see cref="TmdbMovieExtras.Credits" />.</summary>
    public TmdbCredits? Credits { get; init; }

    /// <summary>Gets the images, when asked with <see cref="TmdbMovieExtras.Images" />.</summary>
    public TmdbImages? Images { get; init; }

    /// <summary>Gets the other titles, when asked with <see cref="TmdbMovieExtras.AlternativeTitles" />.</summary>
    public TmdbAlternativeTitles? AlternativeTitles { get; init; }

    /// <summary>Gets the translations, when asked with <see cref="TmdbMovieExtras.Translations" />.</summary>
    public TmdbTranslations? Translations { get; init; }

    /// <summary>Gets the releases and certifications, when asked with <see cref="TmdbMovieExtras.ReleaseDates" />.</summary>
    public TmdbReleaseDates? ReleaseDates { get; init; }
}
