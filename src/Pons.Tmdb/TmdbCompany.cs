using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Company data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbCompany
{
    /// <summary>Gets the description value.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Gets the headquarters value.</summary>
    [JsonPropertyName("headquarters")]
    public string? Headquarters { get; init; }

    /// <summary>Gets the homepage value.</summary>
    [JsonPropertyName("homepage")]
    public string? Homepage { get; init; }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets the logo path value.</summary>
    [JsonPropertyName("logo_path")]
    public string? LogoPath { get; init; }

    /// <summary>Gets the name value.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets the origin country value.</summary>
    [JsonPropertyName("origin_country")]
    public string? OriginCountry { get; init; }

    /// <summary>Gets the parent company value.</summary>
    [JsonPropertyName("parent_company")]
    public TmdbCompanySummary? ParentCompany { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
