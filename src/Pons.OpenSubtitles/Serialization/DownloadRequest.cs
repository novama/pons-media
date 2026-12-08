namespace Pons.OpenSubtitles.Serialization;

/// <summary>The body of <c>POST /download</c>.</summary>
internal sealed record DownloadRequest(int FileId);
