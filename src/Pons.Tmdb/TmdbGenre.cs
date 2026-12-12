using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>A genre.</summary>
public sealed record TmdbGenre
{
    private readonly string? _name;

    /// <summary>Gets the TMDB id.</summary>
    public int Id { get; init; }

    /// <summary>Gets the name in the requested language.</summary>
    public string Name
    {
        get => _name ?? "";
        init => _name = value;
    }


    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
