namespace Pons.OpenSubtitles;

/// <summary>Starts credit-consuming media transcription or legacy audio-language detection.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record AiTranscriptionRequest
{
    /// <summary>Gets a provider name from the transcription service list.</summary>
    public required string Api { get; init; }

    /// <summary>Gets the audio or video file.</summary>
    public required AiFile File { get; init; }

    /// <summary>Gets the source language code, including <c>auto</c> when supported.</summary>
    public required string Language { get; init; }

}
