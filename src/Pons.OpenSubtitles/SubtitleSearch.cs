namespace Pons.OpenSubtitles;

/// <summary>Whether search results include subtitles of a kind, leave them out, or have only them.</summary>
public enum SubtitleFilter
{
    /// <summary>Include them.</summary>
    Include,

    /// <summary>Leave them out.</summary>
    Exclude,

    /// <summary>Only them.</summary>
    Only,
}

/// <summary>
///     What to search with <c>GET /subtitles</c>. A movie by <see cref="TmdbId" /> or <see cref="ImdbId" />; an
///     episode by <see cref="ParentTmdbId" /> or <see cref="ParentImdbId" /> with <see cref="SeasonNumber" /> and
///     <see cref="EpisodeNumber" />.
/// </summary>
public sealed record SubtitleSearch
{
    /// <summary>Gets the language codes, such as <c>en</c>, <c>es</c> or <c>pt-br</c>.</summary>
    public required IReadOnlyList<string> Languages { get; init; }

    /// <summary>Gets the TMDB id of the movie or episode.</summary>
    public int? TmdbId { get; init; }

    /// <summary>Gets the IMDb id of the movie or episode, as a number (<c>tt0021814</c> is 21814).</summary>
    public int? ImdbId { get; init; }

    /// <summary>Gets the TMDB id of the series.</summary>
    public int? ParentTmdbId { get; init; }

    /// <summary>Gets the IMDb id of the series, as a number.</summary>
    public int? ParentImdbId { get; init; }

    /// <summary>Gets the season of the episode.</summary>
    public int? SeasonNumber { get; init; }

    /// <summary>Gets the episode number within its season.</summary>
    public int? EpisodeNumber { get; init; }

    /// <summary>Gets the OpenSubtitles hash of the video (see <see cref="MovieHash" />).</summary>
    public string? MovieHash { get; init; }

    /// <summary>Gets a text to search, when there is no id.</summary>
    public string? Query { get; init; }

    /// <summary>Gets the year, with <see cref="Query" />.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the filter for subtitles for the deaf and hard of hearing.</summary>
    public SubtitleFilter HearingImpaired { get; init; } = SubtitleFilter.Include;

    /// <summary>Gets the filter for subtitles of the foreign parts only.</summary>
    public SubtitleFilter ForeignPartsOnly { get; init; } = SubtitleFilter.Include;

    /// <summary>Gets whether machine translations are included (the API leaves them out by default).</summary>
    public bool MachineTranslated { get; init; }

    /// <summary>Gets whether AI translations are included (the API includes them by default).</summary>
    public bool AiTranslated { get; init; } = true;

    /// <summary>Gets whether only subtitles from trusted sources are returned.</summary>
    public bool TrustedSourcesOnly { get; init; }

    /// <summary>Gets the page, from 1.</summary>
    public int Page { get; init; } = 1;

    /// <summary>
    ///     The query string: parameters sorted by name, values in lowercase, defaults left out, as the API asks to
    ///     avoid a redirect.
    /// </summary>
    /// <exception cref="ArgumentException">No language, or nothing to search by.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The page is below one.</exception>
    internal string ToQueryString()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Page);
        ArgumentNullException.ThrowIfNull(Languages);
        if (Languages.Count == 0 || Languages.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("At least one language is needed, and none can be empty.", nameof(Languages));
        }

        if (TmdbId is null && ImdbId is null && ParentTmdbId is null && ParentImdbId is null && MovieHash is null &&
            string.IsNullOrWhiteSpace(Query))
        {
            throw new ArgumentException("Search by an id, a movie hash or a text.");
        }

        // Values are escaped as they are added.
        var parameters = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            // Commas between the codes stay as they are, as in the API's examples.
            ["languages"] = string.Join(',', Languages.Select(l => Uri.EscapeDataString(l.Trim().ToLowerInvariant()))
                .Distinct().Order(StringComparer.Ordinal)),
        };
        Add(parameters, "tmdb_id", TmdbId);
        Add(parameters, "imdb_id", ImdbId);
        Add(parameters, "parent_tmdb_id", ParentTmdbId);
        Add(parameters, "parent_imdb_id", ParentImdbId);
        Add(parameters, "season_number", SeasonNumber);
        Add(parameters, "episode_number", EpisodeNumber);
        Add(parameters, "year", Year);
        if (MovieHash is not null)
        {
            parameters["moviehash"] = Uri.EscapeDataString(MovieHash.ToLowerInvariant());
        }

        if (!string.IsNullOrWhiteSpace(Query))
        {
            parameters["query"] = Uri.EscapeDataString(Query.Trim().ToLowerInvariant());
        }

        if (HearingImpaired != SubtitleFilter.Include)
        {
            parameters["hearing_impaired"] = Name(HearingImpaired);
        }

        if (ForeignPartsOnly != SubtitleFilter.Include)
        {
            parameters["foreign_parts_only"] = Name(ForeignPartsOnly);
        }

        if (MachineTranslated)
        {
            parameters["machine_translated"] = "include";
        }

        if (!AiTranslated)
        {
            parameters["ai_translated"] = "exclude";
        }

        if (TrustedSourcesOnly)
        {
            parameters["trusted_sources"] = "only";
        }

        if (Page > 1)
        {
            parameters["page"] = Number(Page);
        }

        return string.Join('&', parameters.Select(p => $"{p.Key}={p.Value}"));
    }

    private static void Add(SortedDictionary<string, string> parameters, string name, int? value)
    {
        if (value is { } number)
        {
            parameters[name] = Number(number);
        }
    }

    private static string Number(int value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);

    private static string Name(SubtitleFilter filter) => filter switch
    {
        SubtitleFilter.Exclude => "exclude",
        SubtitleFilter.Only => "only",
        _ => "include",
    };
}
