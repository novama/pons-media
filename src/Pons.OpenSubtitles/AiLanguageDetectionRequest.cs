namespace Pons.OpenSubtitles;

/// <summary>Starts credit-consuming audio-language detection.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record AiLanguageDetectionRequest
{
    /// <summary>Gets the audio or video file.</summary>
    public required AiFile File { get; init; }

    /// <summary>Gets the media duration in seconds, when known.</summary>
    public double? Duration { get; init; }

}
