using System.Buffers.Binary;
using System.Globalization;

namespace Pons.OpenSubtitles;

/// <summary>
///     The OpenSubtitles hash of a video: its length plus the 64-bit little-endian words of its first and last
///     64 KiB, as 16 lowercase hexadecimal digits. A subtitle found by this hash was made for that very file.
/// </summary>
/// <remarks>
///     Editing a file changes its hash when the edit touches its first or last 64 KiB (MP4 headers often sit
///     there), so compute it before editing.
/// </remarks>
public static class MovieHash
{
    private const int ChunkSize = 64 * 1024;

    /// <summary>Computes the hash of a file.</summary>
    /// <param name="path">The video.</param>
    /// <returns>The hash; <see langword="null" /> for a file under 128 KiB, which the hash is not defined for.</returns>
    public static string? Compute(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1, FileOptions.RandomAccess);
        return Compute(stream);
    }

    /// <summary>Computes the hash of a seekable stream.</summary>
    /// <param name="stream">The video.</param>
    /// <returns>The hash; <see langword="null" /> for a stream under 128 KiB.</returns>
    public static string? Compute(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        var length = stream.Length;
        if (length < 2 * ChunkSize)
        {
            return null;
        }

        var hash = unchecked((ulong)length);
        var buffer = new byte[ChunkSize];
        foreach (var start in new[] { 0, length - ChunkSize })
        {
            stream.Position = start;
            stream.ReadExactly(buffer);
            for (var i = 0; i < ChunkSize; i += 8)
            {
                hash = unchecked(hash + BinaryPrimitives.ReadUInt64LittleEndian(buffer.AsSpan(i)));
            }
        }

        return hash.ToString("x16", CultureInfo.InvariantCulture);
    }
}
