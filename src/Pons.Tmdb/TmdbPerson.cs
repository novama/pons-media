using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Person data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbPerson
{
    /// <summary>Gets the adult value.</summary>
    [JsonPropertyName("adult")]
    public bool? Adult { get; init; }

    /// <summary>Gets the also known as value.</summary>
    [JsonPropertyName("also_known_as")]
    public IReadOnlyList<string> AlsoKnownAs { get => field ?? []; init; }

    /// <summary>Gets the biography value.</summary>
    [JsonPropertyName("biography")]
    public string? Biography { get; init; }

    /// <summary>Gets the birthday value.</summary>
    [JsonPropertyName("birthday")]
    public string? Birthday { get; init; }

    /// <summary>Gets the deathday value.</summary>
    [JsonPropertyName("deathday")]
    public string? Deathday { get; init; }

    /// <summary>Gets the gender value.</summary>
    [JsonPropertyName("gender")]
    public int? Gender { get; init; }

    /// <summary>Gets the homepage value.</summary>
    [JsonPropertyName("homepage")]
    public string? Homepage { get; init; }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets the imdb id value.</summary>
    [JsonPropertyName("imdb_id")]
    public string? ImdbId { get; init; }

    /// <summary>Gets the known for department value.</summary>
    [JsonPropertyName("known_for_department")]
    public string? KnownForDepartment { get; init; }

    /// <summary>Gets the name value.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets the place of birth value.</summary>
    [JsonPropertyName("place_of_birth")]
    public string? PlaceOfBirth { get; init; }

    /// <summary>Gets the popularity value.</summary>
    [JsonPropertyName("popularity")]
    public double? Popularity { get; init; }

    /// <summary>Gets the profile path value.</summary>
    [JsonPropertyName("profile_path")]
    public string? ProfilePath { get; init; }

    /// <summary>Gets movie credits when appended to this response.</summary>
    public TmdbPersonCredits? MovieCredits { get; init; }

    /// <summary>Gets TV credits when appended to this response.</summary>
    public TmdbPersonCredits? TvCredits { get; init; }

    /// <summary>Gets combined credits when appended to this response.</summary>
    public TmdbPersonCredits? CombinedCredits { get; init; }

    /// <summary>Gets images when appended to this response.</summary>
    public TmdbImages? Images { get; init; }

    /// <summary>Gets external identifiers when appended to this response.</summary>
    public TmdbExternalIds? ExternalIds { get; init; }

    /// <summary>Gets translations when appended to this response.</summary>
    public TmdbTranslations? Translations { get; init; }

    /// <summary>Gets tagged images when appended to this response.</summary>
    public TmdbPage<TmdbTaggedImage>? TaggedImages { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
