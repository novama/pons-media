using System.Text.Json.Serialization;
using Pons.Plex.Serialization;

namespace Pons.Plex;

/// <summary>A version of an item: its video, audio and files.</summary>
public sealed record PlexMedia
{
    private readonly IReadOnlyList<PlexPart>? _parts;

    /// <summary>Gets the id of the version.</summary>
    public int Id { get; init; }

    /// <summary>Gets the duration.</summary>
    [JsonConverter(typeof(MillisecondsConverter))]
    public TimeSpan? Duration { get; init; }

    /// <summary>Gets the bit rate in kbit/s.</summary>
    public int? Bitrate { get; init; }

    /// <summary>Gets the width in pixels.</summary>
    public int? Width { get; init; }

    /// <summary>Gets the height in pixels.</summary>
    public int? Height { get; init; }

    /// <summary>Gets the width divided by the height.</summary>
    public double? AspectRatio { get; init; }

    /// <summary>Gets the resolution, such as <c>1080</c> or <c>4k</c>.</summary>
    public string? VideoResolution { get; init; }

    /// <summary>Gets the video codec, such as <c>h264</c>.</summary>
    public string? VideoCodec { get; init; }

    /// <summary>Gets the frame rate class, such as <c>24p</c>.</summary>
    public string? VideoFrameRate { get; init; }

    /// <summary>Gets the audio codec, such as <c>aac</c>.</summary>
    public string? AudioCodec { get; init; }

    /// <summary>Gets the number of audio channels.</summary>
    public int? AudioChannels { get; init; }

    /// <summary>Gets the container, such as <c>mkv</c>.</summary>
    public string? Container { get; init; }

    /// <summary>Gets the files.</summary>
    [JsonPropertyName("Part")]
    public IReadOnlyList<PlexPart> Parts
    {
        get => _parts ?? [];
        init => _parts = value;
    }
}
