using Pons.OpenSubtitles.Serialization;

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
    /// <summary>Gets language codes, such as <c>en</c> or <c>pt-br</c>; an empty list searches all languages.</summary>
    public required IReadOnlyList<string> Languages { get; init; }

    /// <summary>Gets the OpenSubtitles feature id of a movie or episode (<c>id</c>).</summary>
    public int? FeatureId { get; init; }

    /// <summary>Gets the OpenSubtitles feature id of a series.</summary>
    public int? ParentFeatureId { get; init; }

    /// <summary>Gets an uploader id for listing that user's uploads; use without other search filters.</summary>
    public int? UploaderId { get; init; }

    /// <summary>Gets <c>movie</c>, <c>episode</c> or <c>all</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the provider field to sort by, such as <c>download_count</c> or <c>upload_date</c>.</summary>
    public string? OrderBy { get; init; }

    /// <summary>Gets <c>asc</c> or <c>desc</c>.</summary>
    public string? OrderDirection { get; init; }

    /// <summary>Gets whether only exact movie-hash matches are returned; requires <see cref="MovieHash" />.</summary>
    public bool MovieHashMatchesOnly { get; init; }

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
    /// <exception cref="ArgumentException">A search parameter or combination is invalid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The page is below one.</exception>
    internal string ToQueryString()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Page);
        ArgumentNullException.ThrowIfNull(Languages);
        if (Languages.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("Language codes cannot be empty.", nameof(Languages));
        }

        QueryValidation.Positive(FeatureId, nameof(FeatureId));
        QueryValidation.Positive(ParentFeatureId, nameof(ParentFeatureId));
        QueryValidation.Positive(UploaderId, nameof(UploaderId));
        QueryValidation.Positive(TmdbId, nameof(TmdbId));
        QueryValidation.Positive(ImdbId, nameof(ImdbId));
        QueryValidation.Positive(ParentTmdbId, nameof(ParentTmdbId));
        QueryValidation.Positive(ParentImdbId, nameof(ParentImdbId));
        QueryValidation.Positive(Year, nameof(Year));
        if (SeasonNumber is { } season)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(season, nameof(SeasonNumber));
        }

        if (EpisodeNumber is { } episode)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(episode, nameof(EpisodeNumber));
        }

        if (!Enum.IsDefined(HearingImpaired))
        {
            throw new ArgumentOutOfRangeException(nameof(HearingImpaired), "Supply a defined subtitle filter.");
        }

        if (!Enum.IsDefined(ForeignPartsOnly))
        {
            throw new ArgumentOutOfRangeException(nameof(ForeignPartsOnly), "Supply a defined subtitle filter.");
        }

        if (MovieHash is not null && (MovieHash.Length != 16 || MovieHash.Any(c => !char.IsAsciiHexDigit(c))))
        {
            throw new ArgumentException("A movie hash must contain 16 hexadecimal characters.", nameof(MovieHash));
        }

        if (MovieHashMatchesOnly && MovieHash is null)
        {
            throw new ArgumentException("Hash-only matching needs a movie hash.", nameof(MovieHashMatchesOnly));
        }

        if (UploaderId is not null && (Languages.Count > 0 || FeatureId is not null || ParentFeatureId is not null ||
            TmdbId is not null || ImdbId is not null || ParentTmdbId is not null || ParentImdbId is not null ||
            MovieHash is not null || !string.IsNullOrWhiteSpace(Query) || Year is not null || Type is not null ||
            SeasonNumber is not null || EpisodeNumber is not null || HearingImpaired != SubtitleFilter.Include ||
            ForeignPartsOnly != SubtitleFilter.Include || MachineTranslated || !AiTranslated || TrustedSourcesOnly))
        {
            throw new ArgumentException("Uploader listing must be used without other search filters.", nameof(UploaderId));
        }

        // Values are escaped as they are added.
        var parameters = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            // Commas between the codes stay as they are, as in the API's examples.
            ["languages"] = string.Join(',', Languages.Select(l => Uri.EscapeDataString(l.Trim().ToLowerInvariant()))
                .Distinct().Order(StringComparer.Ordinal)),
        };
        if (Languages.Count == 0)
        {
            parameters.Remove("languages");
        }

        Add(parameters, "id", FeatureId);
        Add(parameters, "parent_feature_id", ParentFeatureId);
        Add(parameters, "uploader_id", UploaderId);
        if (QueryValidation.Choice(Type, nameof(Type), "movie", "episode", "all") is { } type && type != "all")
        {
            parameters["type"] = type;
        }

        if (OrderBy is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(OrderBy);
            parameters["order_by"] = Uri.EscapeDataString(OrderBy.Trim().ToLowerInvariant());
        }

        if (QueryValidation.Choice(OrderDirection, nameof(OrderDirection), "asc", "desc") is { } direction)
        {
            parameters["order_direction"] = direction;
        }

        if (MovieHashMatchesOnly)
        {
            parameters["moviehash_match"] = "only";
        }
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
