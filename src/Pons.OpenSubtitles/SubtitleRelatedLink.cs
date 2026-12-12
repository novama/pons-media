namespace Pons.OpenSubtitles;

/// <summary>A related feature link.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record SubtitleRelatedLink
{
    /// <summary>Gets the link label.</summary>
    public string? Label { get; init; }

    /// <summary>Gets the page address.</summary>
    public Uri? Url { get; init; }

    /// <summary>Gets the image address.</summary>
    public Uri? ImgUrl { get; init; }

}
