using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Credits Guest Star data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbCreditsGuestStar
{
    /// <summary>Gets the character value.</summary>
    [JsonPropertyName("character")]
    public string? Character { get; init; }

    /// <summary>Gets the credit id value.</summary>
    [JsonPropertyName("credit_id")]
    public string? CreditId { get; init; }

    /// <summary>Gets the order value.</summary>
    [JsonPropertyName("order")]
    public int? Order { get; init; }

    /// <summary>Gets the adult value.</summary>
    [JsonPropertyName("adult")]
    public bool? Adult { get; init; }

    /// <summary>Gets the gender value.</summary>
    [JsonPropertyName("gender")]
    public int? Gender { get; init; }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets the known for department value.</summary>
    [JsonPropertyName("known_for_department")]
    public string? KnownForDepartment { get; init; }

    /// <summary>Gets the name value.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets the original name value.</summary>
    [JsonPropertyName("original_name")]
    public string? OriginalName { get; init; }

    /// <summary>Gets the popularity value.</summary>
    [JsonPropertyName("popularity")]
    public double? Popularity { get; init; }

    /// <summary>Gets the profile path value.</summary>
    [JsonPropertyName("profile_path")]
    public string? ProfilePath { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
