namespace Pons.OpenSubtitles;

/// <summary>A recently processed group of media files.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record AiRecentMedia
{
    /// <summary>Gets the media id.</summary>
    public int Id { get; init; }

    /// <summary>Gets the timestamp as Unix seconds.</summary>
    public long Time { get; init; }

    /// <summary>Gets the provider-formatted timestamp.</summary>
    public string? TimeStr { get; init; }

    /// <summary>Gets the available file names.</summary>
    public IReadOnlyList<string> Files { get => field ?? []; init; }

}
