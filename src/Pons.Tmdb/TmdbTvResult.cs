using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>A series in search or <c>find</c> results.</summary>
public sealed record TmdbTvResult
{
    private readonly string? _name;
    private readonly IReadOnlyList<int>? _genreIds;
    private readonly IReadOnlyList<string>? _originCountry;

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

    /// <summary>Gets the first air date, <c>yyyy-MM-dd</c>; empty when unknown.</summary>
    public string? FirstAirDate { get; init; }

    /// <summary>Gets the ids of the genres; <see cref="TmdbClient.GetTvGenresAsync" /> names them.</summary>
    public IReadOnlyList<int> GenreIds
    {
        get => _genreIds ?? [];
        init => _genreIds = value;
    }

    /// <summary>Gets the countries of origin, ISO 3166-1 codes such as <c>US</c>.</summary>
    public IReadOnlyList<string> OriginCountry
    {
        get => _originCountry ?? [];
        init => _originCountry = value;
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

    /// <summary>Gets the media type value.</summary>
    [JsonPropertyName("media_type")]
    public string? MediaType { get; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
