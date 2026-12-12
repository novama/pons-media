using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>The rating of a series in one country.</summary>
public sealed record TmdbContentRating
{
    private readonly string? _country;
    private readonly string? _rating;
    private readonly IReadOnlyList<string>? _descriptors;

    /// <summary>Gets the country, an ISO 3166-1 code such as <c>US</c>.</summary>
    [JsonPropertyName("iso_3166_1")]
    public string Country
    {
        get => _country ?? "";
        init => _country = value;
    }

    /// <summary>Gets the rating, such as <c>TV-MA</c>.</summary>
    public string Rating
    {
        get => _rating ?? "";
        init => _rating = value;
    }

    /// <summary>Gets the content descriptors of the rating.</summary>
    public IReadOnlyList<string> Descriptors
    {
        get => _descriptors ?? [];
        init => _descriptors = value;
    }


    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
