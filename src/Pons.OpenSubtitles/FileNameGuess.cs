using System.Text.Json;
using System.Text.Json.Serialization;
using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles;

/// <summary>What the name of a video file tells, from <c>GET /utilities/guessit</c>.</summary>
public sealed record FileNameGuess
{
    /// <summary>Gets additional guessit fields, whose set varies with the parsed file name.</summary>
    // A setter is required for extension data with source-generated deserialization of init-only models.
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);

    private readonly IReadOnlyList<string>? _other;

    /// <summary>Gets the title, as written in the name.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the year.</summary>
    [JsonConverter(typeof(LenientInt32Converter))]
    public int? Year { get; init; }

    /// <summary>Gets the season of an episode.</summary>
    [JsonConverter(typeof(LenientInt32Converter))]
    public int? Season { get; init; }

    /// <summary>Gets the episode number within its season; the first one when the file holds several.</summary>
    [JsonConverter(typeof(LenientInt32Converter))]
    public int? Episode { get; init; }

    /// <summary>Gets the episode title, when the name has one.</summary>
    public string? EpisodeTitle { get; init; }

    /// <summary>Gets the kind: <c>movie</c> or <c>episode</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the resolution, such as <c>1080p</c>.</summary>
    public string? ScreenSize { get; init; }

    /// <summary>Gets the source, such as <c>Blu-ray</c>, <c>Web</c> or <c>HDTV</c>.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the streaming service, such as <c>Netflix</c>.</summary>
    public string? StreamingService { get; init; }

    /// <summary>Gets the video codec, such as <c>H.264</c>.</summary>
    public string? VideoCodec { get; init; }

    /// <summary>Gets the audio codec, such as <c>Dolby Digital</c>.</summary>
    [JsonConverter(typeof(LenientStringConverter))]
    public string? AudioCodec { get; init; }

    /// <summary>Gets the release group.</summary>
    public string? ReleaseGroup { get; init; }

    /// <summary>Gets the container, such as <c>mkv</c>.</summary>
    public string? Container { get; init; }

    /// <summary>Gets the MIME type, such as <c>video/x-matroska</c>.</summary>
    public string? Mimetype { get; init; }

    /// <summary>Gets other tags of the name, such as <c>Proper</c> or <c>Remux</c>.</summary>
    [JsonConverter(typeof(StringListConverter))]
    public IReadOnlyList<string> Other
    {
        get => _other ?? [];
        init => _other = value;
    }
}
