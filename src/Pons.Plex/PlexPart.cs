using System.Text.Json.Serialization;
using Pons.Plex.Serialization;

namespace Pons.Plex;

/// <summary>A file of a media version.</summary>
public sealed record PlexPart
{
    /// <summary>Gets the id of the part.</summary>
    public int Id { get; init; }

    /// <summary>Gets the server path of the stream of the file.</summary>
    public string? Key { get; init; }

    /// <summary>Gets the path of the file on the server.</summary>
    public string? File { get; init; }

    /// <summary>Gets the size in bytes.</summary>
    public long Size { get; init; }

    /// <summary>Gets the duration.</summary>
    [JsonConverter(typeof(MillisecondsConverter))]
    public TimeSpan? Duration { get; init; }

    /// <summary>Gets the container, such as <c>mkv</c>.</summary>
    public string? Container { get; init; }
}
