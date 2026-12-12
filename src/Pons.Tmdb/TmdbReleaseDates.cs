using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>The releases of a movie by country, with their certifications.</summary>
public sealed record TmdbReleaseDates
{
    private readonly IReadOnlyList<TmdbCountryReleaseDates>? _results;

    /// <summary>Gets the countries.</summary>
    public IReadOnlyList<TmdbCountryReleaseDates> Results
    {
        get => _results ?? [];
        init => _results = value;
    }

    /// <summary>Gets the certification of a country, such as <c>PG-13</c> in <c>US</c>.</summary>
    /// <param name="country">The ISO 3166-1 code of the country.</param>
    /// <returns>
    ///     The certification of the theatrical release, else of the first release that has one;
    ///     <see langword="null" /> when the country has none.
    /// </returns>
    public string? CertificationFor(string country)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(country);
        var releases = Results.FirstOrDefault(r => string.Equals(r.Country, country, StringComparison.OrdinalIgnoreCase))
            ?.ReleaseDates.Where(r => !string.IsNullOrWhiteSpace(r.Certification)).ToList();
        if (releases is not { Count: > 0 })
        {
            return null;
        }

        return (releases.FirstOrDefault(r => r.Type == TmdbReleaseType.Theatrical) ?? releases[0]).Certification;
    }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
