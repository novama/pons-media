namespace Pons.Tmdb;

/// <summary>The details of a series.</summary>
public sealed record TmdbTv
{
    private readonly string? _name;
    private readonly IReadOnlyList<TmdbGenre>? _genres;
    private readonly IReadOnlyList<TmdbSeasonSummary>? _seasons;

    /// <summary>Gets the TMDB id.</summary>
    public int Id { get; init; }

    /// <summary>Gets the name in the requested language.</summary>
    public string Name
    {
        get => _name ?? "";
        init => _name = value;
    }

    /// <summary>Gets the name in the original language.</summary>
    public string? OriginalName { get; init; }

    /// <summary>Gets the original language, an ISO 639-1 code such as <c>en</c>.</summary>
    public string? OriginalLanguage { get; init; }

    /// <summary>Gets the synopsis in the requested language; empty when TMDB has none.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the tagline in the requested language.</summary>
    public string? Tagline { get; init; }

    /// <summary>Gets the first air date, <c>yyyy-MM-dd</c>; empty when unknown.</summary>
    public string? FirstAirDate { get; init; }

    /// <summary>Gets the air date of the last episode, <c>yyyy-MM-dd</c>; empty when unknown.</summary>
    public string? LastAirDate { get; init; }

    /// <summary>Gets the status, such as <c>Ended</c> or <c>Returning Series</c>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets a value indicating whether the series is still being made.</summary>
    public bool InProduction { get; init; }

    /// <summary>Gets the number of seasons.</summary>
    public int NumberOfSeasons { get; init; }

    /// <summary>Gets the number of episodes.</summary>
    public int NumberOfEpisodes { get; init; }

    /// <summary>Gets the genres.</summary>
    public IReadOnlyList<TmdbGenre> Genres
    {
        get => _genres ?? [];
        init => _genres = value;
    }

    /// <summary>Gets the seasons, specials included.</summary>
    public IReadOnlyList<TmdbSeasonSummary> Seasons
    {
        get => _seasons ?? [];
        init => _seasons = value;
    }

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

    /// <summary>Gets the cast and crew of the latest season, when asked with <see cref="TmdbTvExtras.Credits" />.</summary>
    public TmdbCredits? Credits { get; init; }

    /// <summary>Gets the images, when asked with <see cref="TmdbTvExtras.Images" />.</summary>
    public TmdbImages? Images { get; init; }

    /// <summary>Gets the other titles, when asked with <see cref="TmdbTvExtras.AlternativeTitles" />.</summary>
    public TmdbAlternativeTitles? AlternativeTitles { get; init; }

    /// <summary>Gets the translations, when asked with <see cref="TmdbTvExtras.Translations" />.</summary>
    public TmdbTranslations? Translations { get; init; }

    /// <summary>Gets the ratings by country, when asked with <see cref="TmdbTvExtras.ContentRatings" />.</summary>
    public TmdbContentRatings? ContentRatings { get; init; }
}
