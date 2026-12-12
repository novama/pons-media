namespace Pons.OpenSubtitles;

/// <summary>Starts a credit-consuming subtitle translation.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record AiTranslationRequest
{
    /// <summary>Gets a provider name from the translation service list.</summary>
    public required string Api { get; init; }

    /// <summary>Gets the subtitle file to translate.</summary>
    public required AiFile File { get; init; }

    /// <summary>Gets the destination language code.</summary>
    public required string TranslateTo { get; init; }

    /// <summary>Gets the source language code; omitted means automatic detection.</summary>
    public string? TranslateFrom { get; init; }

    /// <summary>Gets the associated subtitle file id, when available.</summary>
    public int? FileId { get; init; }

}
