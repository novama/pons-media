using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>The texts of a movie or series in one language and country.</summary>
public sealed record TmdbTranslation
{
    private readonly string? _country;
    private readonly string? _language;
    private readonly TmdbTranslationData? _data;

    /// <summary>Gets the country, an ISO 3166-1 code such as <c>US</c>.</summary>
    [JsonPropertyName("iso_3166_1")]
    public string Country
    {
        get => _country ?? "";
        init => _country = value;
    }

    /// <summary>Gets the language, an ISO 639-1 code such as <c>es</c>.</summary>
    [JsonPropertyName("iso_639_1")]
    public string Language
    {
        get => _language ?? "";
        init => _language = value;
    }

    /// <summary>Gets the name of the language in that language, such as <c>Español</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the name of the language in English.</summary>
    public string? EnglishName { get; init; }

    /// <summary>Gets the translated texts.</summary>
    public TmdbTranslationData Data
    {
        get => _data ?? new TmdbTranslationData();
        init => _data = value;
    }


    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
