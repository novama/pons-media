using System.Text.Json;
using System.Text.Json.Serialization;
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

    /// <summary>Gets the adult value.</summary>
    [JsonPropertyName("adult")]
    public bool? Adult { get; init; }

    /// <summary>Gets the budget value.</summary>
    [JsonPropertyName("budget")]
    public long? Budget { get; init; }

    /// <summary>Gets the homepage value.</summary>
    [JsonPropertyName("homepage")]
    public string? Homepage { get; init; }

    /// <summary>Gets the origin country value.</summary>
    [JsonPropertyName("origin_country")]
    public IReadOnlyList<string> OriginCountry { get => field ?? []; init; }

    /// <summary>Gets the popularity value.</summary>
    [JsonPropertyName("popularity")]
    public double? Popularity { get; init; }

    /// <summary>Gets the production companies value.</summary>
    [JsonPropertyName("production_companies")]
    public IReadOnlyList<TmdbCompanySummary> ProductionCompanies { get => field ?? []; init; }

    /// <summary>Gets the production countries value.</summary>
    [JsonPropertyName("production_countries")]
    public IReadOnlyList<TmdbCountry> ProductionCountries { get => field ?? []; init; }

    /// <summary>Gets the revenue value.</summary>
    [JsonPropertyName("revenue")]
    public long? Revenue { get; init; }

    /// <summary>Gets the spoken languages value.</summary>
    [JsonPropertyName("spoken_languages")]
    public IReadOnlyList<TmdbLanguage> SpokenLanguages { get => field ?? []; init; }

    /// <summary>Gets the video value.</summary>
    [JsonPropertyName("video")]
    public bool? Video { get; init; }

    /// <summary>Gets videos when requested with append_to_response.</summary>
    public TmdbVideos? Videos { get; init; }

    /// <summary>Gets keywords when requested with append_to_response.</summary>
    public TmdbKeywords? Keywords { get; init; }

    /// <summary>Gets watch providers when requested with append_to_response.</summary>
    public TmdbWatchProviders? WatchProviders { get; init; }

    /// <summary>Gets recommendations when requested with append_to_response.</summary>
    public TmdbPage<TmdbMovieResult>? Recommendations { get; init; }

    /// <summary>Gets similar when requested with append_to_response.</summary>
    public TmdbPage<TmdbMovieResult>? Similar { get; init; }

    /// <summary>Gets reviews when requested with append_to_response.</summary>
    public TmdbPage<TmdbReview>? Reviews { get; init; }

    /// <summary>Gets lists when requested with append_to_response.</summary>
    public TmdbPage<TmdbListSummary>? Lists { get; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
