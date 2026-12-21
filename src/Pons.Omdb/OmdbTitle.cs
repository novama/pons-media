using System.Text.Json.Serialization;

namespace Pons.Omdb;

/// <summary>An OMDb title. Unavailable text is null; provider-formatted years, dates and numbers remain text.</summary>
public sealed record OmdbTitle
{
    /// <summary>Gets the IMDb title identifier.</summary>
    [JsonPropertyName("imdbID")]
    public string? ImdbId { get; init; }

    /// <summary>Gets the provider title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the year text, including series intervals.</summary>
    public string? Year { get; init; }

    /// <summary>Gets the open-ended provider media type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the content classification.</summary>
    public string? Rated { get; init; }

    /// <summary>Gets the release date as provider-formatted text.</summary>
    public string? Released { get; init; }

    /// <summary>Gets the runtime text, including its unit.</summary>
    public string? Runtime { get; init; }

    /// <summary>Gets the provider-formatted genres.</summary>
    public string? Genre { get; init; }

    /// <summary>Gets the provider-formatted directors.</summary>
    public string? Director { get; init; }

    /// <summary>Gets the provider-formatted writers.</summary>
    public string? Writer { get; init; }

    /// <summary>Gets the provider-formatted cast.</summary>
    public string? Actors { get; init; }

    /// <summary>Gets the requested synopsis.</summary>
    public string? Plot { get; init; }

    /// <summary>Gets the provider-formatted languages.</summary>
    public string? Language { get; init; }

    /// <summary>Gets the provider-formatted countries.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the awards text.</summary>
    public string? Awards { get; init; }

    /// <summary>Gets the poster address; no image is downloaded.</summary>
    public string? Poster { get; init; }

    /// <summary>Gets the Metacritic score text.</summary>
    public string? Metascore { get; init; }

    /// <summary>Gets the IMDb rating text.</summary>
    [JsonPropertyName("imdbRating")]
    public string? ImdbRating { get; init; }

    /// <summary>Gets the IMDb vote count text, preserving separators.</summary>
    [JsonPropertyName("imdbVotes")]
    public string? ImdbVotes { get; init; }

    /// <summary>Gets the series season count text.</summary>
    [JsonPropertyName("totalSeasons")]
    public string? TotalSeasons { get; init; }

    /// <summary>Gets ratings in their original source scales.</summary>
    public IReadOnlyList<OmdbRating> Ratings { get => field ?? []; init; } = [];

    // Provider status is consumed by the client, not exposed as a successful title property.
    [JsonInclude]
    internal string? Response { get; init; }

    [JsonInclude]
    internal string? Error { get; init; }
}
