namespace Pons.OpenSubtitles;

/// <summary>An in-memory file for an AI multipart upload (at most 100 MB).</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record AiFile
{
    /// <summary>Gets the file name without a directory path.</summary>
    public required string FileName { get; init; }

    /// <summary>Gets the bytes. The caller owns the memory and must keep it unchanged until the request completes.</summary>
    public required ReadOnlyMemory<byte> Content { get; init; }

    internal void Validate()
    {
        Serialization.QueryValidation.FileName(FileName);
        if (Content.IsEmpty || Content.Length > 100_000_000)
        {
            throw new ArgumentOutOfRangeException(nameof(Content), "Supply between 1 and 100,000,000 bytes.");
        }
    }
}
