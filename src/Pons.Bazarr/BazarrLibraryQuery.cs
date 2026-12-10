namespace Pons.Bazarr;

/// <summary>Paging and filters for library reads.</summary>
/// <remarks>Do not mutate supplied collections while a request or enumeration is running.</remarks>
public sealed record BazarrLibraryQuery
{
    /// <summary>Gets the zero-based paging offset.</summary>
    public int Start { get; init; }

    /// <summary>Gets the positive page length.</summary>
    public int Length { get; init; } = 50;

    /// <summary>Gets the endpoint-supported sort field.</summary>
    public string SortBy { get; init; } = "title";

    /// <summary>Gets whether sorting is descending.</summary>
    public bool SortDescending { get; init; }

    /// <summary>Gets the optional monitored-status filter.</summary>
    public bool? Monitored { get; init; }

    /// <summary>Gets the optional missing-subtitles filter.</summary>
    public bool? MissingSubtitles { get; init; }

    /// <summary>Gets the optional positive language-profile identifier.</summary>
    public int? LanguageProfileId { get; init; }

    /// <summary>Gets whether to return entries with no profile; excludes LanguageProfileId.</summary>
    public bool WithoutLanguageProfile { get; init; }

    /// <summary>Gets the optional audio language name.</summary>
    public string? AudioLanguage { get; init; }

    /// <summary>Gets the tag labels to match; the server matches any supplied tag.</summary>
    public IReadOnlyList<string> Tags { get => field ?? []; init; } = [];
}
