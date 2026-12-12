namespace Pons.OpenSubtitles;

/// <summary>An available translation or transcription provider.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record AiService
{
    /// <summary>Gets the provider identifier sent as <c>api</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets its display name.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets its description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the billing unit.</summary>
    public string? Pricing { get; init; }

    /// <summary>Gets the provider reliability label.</summary>
    public string? Reliability { get; init; }

    /// <summary>Gets the current unit price.</summary>
    public decimal? Price { get; init; }

    /// <summary>Gets the supported languages.</summary>
    public IReadOnlyList<SubtitleLanguage> LanguagesSupported { get => field ?? []; init; }

}
