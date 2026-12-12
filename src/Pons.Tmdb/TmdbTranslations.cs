using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>The translations of a movie or series.</summary>
public sealed record TmdbTranslations
{
    private readonly IReadOnlyList<TmdbTranslation>? _translations;

    /// <summary>Gets the translations.</summary>
    public IReadOnlyList<TmdbTranslation> Translations
    {
        get => _translations ?? [];
        init => _translations = value;
    }

    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
