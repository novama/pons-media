using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>A release of a movie in one country.</summary>
public sealed record TmdbReleaseDate
{
    private readonly IReadOnlyList<string>? _descriptors;

    /// <summary>Gets the certification, such as <c>PG-13</c>; empty when none.</summary>
    public string? Certification { get; init; }

    /// <summary>Gets the content descriptors of the certification.</summary>
    public IReadOnlyList<string> Descriptors
    {
        get => _descriptors ?? [];
        init => _descriptors = value;
    }

    /// <summary>Gets the language, an ISO 639-1 code such as <c>es</c>; empty when it does not apply.</summary>
    [JsonPropertyName("iso_639_1")]
    public string? Language { get; init; }

    /// <summary>Gets a note, such as the city of a premiere.</summary>
    public string? Note { get; init; }

    /// <summary>Gets the release date.</summary>
    public DateTimeOffset? ReleaseDate { get; init; }

    /// <summary>Gets the kind of release.</summary>
    public TmdbReleaseType Type { get; init; }


    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
