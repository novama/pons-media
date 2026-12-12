using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>The releases of a movie in one country.</summary>
public sealed record TmdbCountryReleaseDates
{
    private readonly string? _country;
    private readonly IReadOnlyList<TmdbReleaseDate>? _releaseDates;

    /// <summary>Gets the country, an ISO 3166-1 code such as <c>US</c>.</summary>
    [JsonPropertyName("iso_3166_1")]
    public string Country
    {
        get => _country ?? "";
        init => _country = value;
    }

    /// <summary>Gets the releases.</summary>
    public IReadOnlyList<TmdbReleaseDate> ReleaseDates
    {
        get => _releaseDates ?? [];
        init => _releaseDates = value;
    }


    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
