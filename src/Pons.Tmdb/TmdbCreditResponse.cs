using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Credit Response data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbCreditResponse
{
    /// <summary>Gets the credit type value.</summary>
    [JsonPropertyName("credit_type")]
    public string? CreditType { get; init; }

    /// <summary>Gets the department value.</summary>
    [JsonPropertyName("department")]
    public string? Department { get; init; }

    /// <summary>Gets the job value.</summary>
    [JsonPropertyName("job")]
    public string? Job { get; init; }

    /// <summary>Gets the media value.</summary>
    [JsonPropertyName("media")]
    public TmdbCreditResponseMedia? Media { get; init; }

    /// <summary>Gets the media type value.</summary>
    [JsonPropertyName("media_type")]
    public string? MediaType { get; init; }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Gets the person value.</summary>
    [JsonPropertyName("person")]
    public TmdbCreditResponsePerson? Person { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
