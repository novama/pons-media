namespace Pons.OpenSubtitles;

/// <summary>The format and language of an uploaded subtitle.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record SubtitleLanguageDetection
{
    /// <summary>Gets the detected subtitle format.</summary>
    public string? Format { get; init; }

    /// <summary>Gets the content type label.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the detected language.</summary>
    public DetectedLanguage? Language { get; init; }

}
