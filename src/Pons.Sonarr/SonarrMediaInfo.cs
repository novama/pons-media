namespace Pons.Sonarr;

/// <summary>MediaInfo data reported by Sonarr.</summary>
/// <remarks>Treat instances as snapshots; collections are not deeply immutable.</remarks>
public sealed record SonarrMediaInfo
{
    /// <summary>Gets the media-information identifier.</summary>
    public int Id { get; init; }

    /// <summary>Gets the audio codec.</summary>
    public string? AudioCodec { get; init; }

    /// <summary>Gets the audio channel count.</summary>
    public double AudioChannels { get; init; }

    /// <summary>Gets the audio bitrate.</summary>
    public long AudioBitrate { get; init; }

    /// <summary>Gets the server-formatted audio languages.</summary>
    public string? AudioLanguages { get; init; }

    /// <summary>Gets the audio stream count.</summary>
    public int AudioStreamCount { get; init; }

    /// <summary>Gets the video codec.</summary>
    public string? VideoCodec { get; init; }

    /// <summary>Gets the video bitrate.</summary>
    public long VideoBitrate { get; init; }

    /// <summary>Gets the video bit depth.</summary>
    public int VideoBitDepth { get; init; }

    /// <summary>Gets the video frame rate.</summary>
    public double VideoFps { get; init; }

    /// <summary>Gets the dynamic range, including future server values.</summary>
    public string? VideoDynamicRange { get; init; }

    /// <summary>Gets the dynamic-range variant.</summary>
    public string? VideoDynamicRangeType { get; init; }

    /// <summary>Gets the video resolution.</summary>
    public string? Resolution { get; init; }

    /// <summary>Gets the server-formatted runtime.</summary>
    public string? RunTime { get; init; }

    /// <summary>Gets the scan type.</summary>
    public string? ScanType { get; init; }

    /// <summary>Gets the server-formatted subtitle tracks.</summary>
    public string? Subtitles { get; init; }
}
