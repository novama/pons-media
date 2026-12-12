namespace Pons.OpenSubtitles.Serialization;

internal sealed record SubtitleFormats
{
    public IReadOnlyList<string>? OutputFormats { get; init; }
}
