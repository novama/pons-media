using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>The ratings of a series by country.</summary>
public sealed record TmdbContentRatings
{
    private readonly IReadOnlyList<TmdbContentRating>? _results;

    /// <summary>Gets the ratings.</summary>
    public IReadOnlyList<TmdbContentRating> Results
    {
        get => _results ?? [];
        init => _results = value;
    }

    /// <summary>Gets the rating of a country, such as <c>TV-MA</c> in <c>US</c>.</summary>
    /// <param name="country">The ISO 3166-1 code of the country.</param>
    /// <returns>The rating; <see langword="null" /> when the country has none.</returns>
    public string? RatingFor(string country)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(country);
        var rating = Results.FirstOrDefault(r => string.Equals(r.Country, country, StringComparison.OrdinalIgnoreCase))
            ?.Rating;
        return string.IsNullOrWhiteSpace(rating) ? null : rating;
    }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
