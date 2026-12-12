using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>A movie in search or <c>find</c> results.</summary>
public sealed record TmdbMovieResult
{
    private readonly string? _title;
    private readonly IReadOnlyList<int>? _genreIds;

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

    /// <summary>Gets the primary release date, <c>yyyy-MM-dd</c>; empty when unknown.</summary>
    public string? ReleaseDate { get; init; }

    /// <summary>Gets the ids of the genres; <see cref="TmdbClient.GetMovieGenresAsync" /> names them.</summary>
    public IReadOnlyList<int> GenreIds
    {
        get => _genreIds ?? [];
        init => _genreIds = value;
    }

    /// <summary>Gets the path of the poster, for <see cref="TmdbImageConfiguration.ImageUrl" />.</summary>
    public string? PosterPath { get; init; }

    /// <summary>Gets the path of the backdrop, for <see cref="TmdbImageConfiguration.ImageUrl" />.</summary>
    public string? BackdropPath { get; init; }

    /// <summary>Gets the popularity score TMDB ranks by.</summary>
    public double Popularity { get; init; }

    /// <summary>Gets the average vote, from 0 to 10.</summary>
    public double VoteAverage { get; init; }

    /// <summary>Gets the number of votes.</summary>
    public int VoteCount { get; init; }

    /// <summary>Gets the adult value.</summary>
    [JsonPropertyName("adult")]
    public bool? Adult { get; init; }

    /// <summary>Gets the video value.</summary>
    [JsonPropertyName("video")]
    public bool? Video { get; init; }

    /// <summary>Gets the media type value.</summary>
    [JsonPropertyName("media_type")]
    public string? MediaType { get; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
