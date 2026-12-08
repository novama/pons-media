namespace Pons.OpenSubtitles;

/// <summary>A file of a subtitle.</summary>
public sealed record SubtitleFile
{
    /// <summary>Gets the id to download it.</summary>
    public int FileId { get; init; }

    /// <summary>Gets the CD it belongs to, for releases on several CDs.</summary>
    public int? CdNumber { get; init; }

    /// <summary>Gets the file name.</summary>
    public string? FileName { get; init; }
}
