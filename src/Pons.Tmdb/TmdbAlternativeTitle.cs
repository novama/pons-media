using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Another title of a movie or series in one country.</summary>
public sealed record TmdbAlternativeTitle
{
    private readonly string? _country;
    private readonly string? _title;

    /// <summary>Gets the country, an ISO 3166-1 code such as <c>US</c>.</summary>
    [JsonPropertyName("iso_3166_1")]
    public string Country
    {
        get => _country ?? "";
        init => _country = value;
    }

    /// <summary>Gets the title.</summary>
    public string Title
    {
        get => _title ?? "";
        init => _title = value;
    }

    /// <summary>Gets the kind of title, such as <c>Working title</c>; often empty.</summary>
    public string? Type { get; init; }


    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
