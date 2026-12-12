using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>The configuration of the API: where the images are.</summary>
public sealed record TmdbConfiguration
{
    private readonly TmdbImageConfiguration? _images;

    /// <summary>Gets where the images are and in what sizes.</summary>
    public TmdbImageConfiguration Images
    {
        get => _images ?? new TmdbImageConfiguration();
        init => _images = value;
    }

    /// <summary>Gets the change keys value.</summary>
    [JsonPropertyName("change_keys")]
    public IReadOnlyList<string> ChangeKeys { get => field ?? []; init; }

    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
