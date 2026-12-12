using System.Text.Json.Serialization;

namespace Pons.OpenSubtitles;

/// <summary>Language identifiers returned by AI detection.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record DetectedLanguage
{
    /// <summary>Gets the W3C language code.</summary>
    [JsonPropertyName("W3C")]
    public string? W3C { get; init; }

    /// <summary>Gets the language name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets its native name.</summary>
    public string? Native { get; init; }

    /// <summary>Gets the ISO 639-1 code.</summary>
    [JsonPropertyName("ISO_639_1")]
    public string? Iso6391 { get; init; }

    /// <summary>Gets the ISO 639-2 bibliographic code.</summary>
    [JsonPropertyName("ISO_639_2b")]
    public string? Iso6392B { get; init; }

}
