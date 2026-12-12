using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>The ids of a movie or series in other catalogs.</summary>
public sealed record TmdbExternalIds
{
    /// <summary>Gets the IMDb id, such as <c>tt0021814</c>.</summary>
    public string? ImdbId { get; init; }

    /// <summary>Gets the TVDB id of a series.</summary>
    public int? TvdbId { get; init; }

    /// <summary>Gets the Wikidata id, such as <c>Q279378</c>.</summary>
    public string? WikidataId { get; init; }

    /// <summary>Gets the Facebook name.</summary>
    public string? FacebookId { get; init; }

    /// <summary>Gets the Instagram name.</summary>
    public string? InstagramId { get; init; }

    /// <summary>Gets the X (Twitter) name.</summary>
    public string? TwitterId { get; init; }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets the freebase mid value.</summary>
    [JsonPropertyName("freebase_mid")]
    public string? FreebaseMid { get; init; }

    /// <summary>Gets the freebase id value.</summary>
    [JsonPropertyName("freebase_id")]
    public string? FreebaseId { get; init; }

    /// <summary>Gets the tvrage id value.</summary>
    [JsonPropertyName("tvrage_id")]
    public int? TvrageId { get; init; }

    /// <summary>Gets the tiktok id value.</summary>
    [JsonPropertyName("tiktok_id")]
    public string? TiktokId { get; init; }

    /// <summary>Gets the youtube id value.</summary>
    [JsonPropertyName("youtube_id")]
    public string? YoutubeId { get; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
