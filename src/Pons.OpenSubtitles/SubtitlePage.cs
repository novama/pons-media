namespace Pons.OpenSubtitles;

/// <summary>A page of subtitles from <c>GET /subtitles</c>.</summary>
public sealed record SubtitlePage
{
    /// <summary>Gets the server-reported page size, when supplied.</summary>
    public int? PerPage { get; init; }

    private readonly IReadOnlyList<Subtitle>? _data;

    /// <summary>Gets the number of pages.</summary>
    public int TotalPages { get; init; }

    /// <summary>Gets the number of subtitles on every page.</summary>
    public int TotalCount { get; init; }

    /// <summary>Gets this page, from 1.</summary>
    public int Page { get; init; }

    /// <summary>Gets the subtitles of this page.</summary>
    public IReadOnlyList<Subtitle> Data
    {
        get => _data ?? [];
        init => _data = value;
    }
}
