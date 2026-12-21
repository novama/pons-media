using System.Text.Json.Serialization;

namespace Pons.Omdb;

/// <summary>A candidate returned by title search, not a confirmed application match.</summary>
public sealed record OmdbSearchResult
{
    /// <summary>Gets the provider title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the year text, including series intervals, or null when unavailable.</summary>
    public string? Year { get; init; }

    /// <summary>Gets the IMDb title identifier.</summary>
    [JsonPropertyName("imdbID")]
    public string? ImdbId { get; init; }

    /// <summary>Gets the open-ended provider type; unknown future types are preserved.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the poster address, or null when unavailable. No image is downloaded.</summary>
    public string? Poster { get; init; }
}
