using System.Text.Json.Serialization;
using Pons.Plex.Serialization;

namespace Pons.Plex;

/// <summary>
/// An item of a library: a movie, a show, a season or an episode. In search results it can also be a
/// tag, such as an actor or a collection: then <see cref="Type" /> is <c>tag</c>, <see cref="Title" />
/// is the tag's name and <see cref="Key" /> lists the items that carry it.
/// </summary>
public sealed record PlexMetadata
{
    private readonly string? _ratingKey;
    private readonly string? _type;
    private readonly string? _title;
    private readonly IReadOnlyList<PlexGuid>? _guids;
    private readonly IReadOnlyList<PlexTag>? _genres;
    private readonly IReadOnlyList<PlexTag>? _countries;
    private readonly IReadOnlyList<PlexTag>? _directors;
    private readonly IReadOnlyList<PlexTag>? _writers;
    private readonly IReadOnlyList<PlexTag>? _roles;
    private readonly IReadOnlyList<PlexMedia>? _media;

    /// <summary>Gets the id of the item, used by the other calls.</summary>
    public string RatingKey
    {
        get => _ratingKey ?? "";
        init => _ratingKey = value;
    }

    /// <summary>Gets the server path of the item.</summary>
    public string? Key { get; init; }

    /// <summary>Gets the Plex id, such as <c>plex://movie/5d776825880197001ec967c6</c>.</summary>
    [JsonPropertyName("guid")]
    public string? PlexId { get; init; }

    /// <summary>Gets the kind: <c>movie</c>, <c>show</c>, <c>season</c>, <c>episode</c> or, in search results, <c>tag</c>.</summary>
    public string Type
    {
        get => _type ?? "";
        init => _type = value;
    }

    /// <summary>Gets the title.</summary>
    public string Title
    {
        get => _title ?? "";
        init => _title = value;
    }

    // Tags in search results (actors, collections) carry their name in "tag" and have no "title".
    [JsonInclude]
    [JsonPropertyName("tag")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    internal string? TagName
    {
        get => null;
        init
        {
            if (value is not null && _title is null)
            {
                _title = value;
            }
        }
    }

    /// <summary>Gets the title used for sorting.</summary>
    public string? TitleSort { get; init; }

    /// <summary>Gets the original title.</summary>
    public string? OriginalTitle { get; init; }

    /// <summary>Gets the year.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the number of a season or episode.</summary>
    public int? Index { get; init; }

    /// <summary>Gets the season number of an episode.</summary>
    public int? ParentIndex { get; init; }

    /// <summary>Gets the synopsis.</summary>
    public string? Summary { get; init; }

    /// <summary>Gets the tagline.</summary>
    public string? Tagline { get; init; }

    /// <summary>Gets the studio.</summary>
    public string? Studio { get; init; }

    /// <summary>Gets the content rating, such as <c>PG-13</c>.</summary>
    public string? ContentRating { get; init; }

    /// <summary>Gets the critics rating, from 0 to 10.</summary>
    public double? Rating { get; init; }

    /// <summary>Gets the audience rating, from 0 to 10.</summary>
    public double? AudienceRating { get; init; }

    /// <summary>Gets the duration.</summary>
    [JsonConverter(typeof(MillisecondsConverter))]
    public TimeSpan? Duration { get; init; }

    /// <summary>Gets the release or air date.</summary>
    public DateOnly? OriginallyAvailableAt { get; init; }

    /// <summary>Gets when it was added to the library.</summary>
    [JsonConverter(typeof(UnixTimeConverter))]
    public DateTimeOffset? AddedAt { get; init; }

    /// <summary>Gets when it was last updated.</summary>
    [JsonConverter(typeof(UnixTimeConverter))]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>Gets when it was last watched by the user of the token.</summary>
    [JsonConverter(typeof(UnixTimeConverter))]
    public DateTimeOffset? LastViewedAt { get; init; }

    /// <summary>Gets how many times the user of the token watched it.</summary>
    public int? ViewCount { get; init; }

    /// <summary>Gets the number of episodes of a show or season.</summary>
    public int? LeafCount { get; init; }

    /// <summary>Gets the number of watched episodes of a show or season.</summary>
    public int? ViewedLeafCount { get; init; }

    /// <summary>Gets the number of seasons of a show, or of episodes of a season.</summary>
    public int? ChildCount { get; init; }

    /// <summary>Gets the server path of the poster.</summary>
    public string? Thumb { get; init; }

    /// <summary>Gets the server path of the background art.</summary>
    public string? Art { get; init; }

    /// <summary>Gets the id of the season of an episode, or of the show of a season.</summary>
    public string? ParentRatingKey { get; init; }

    /// <summary>Gets the id of the show of an episode.</summary>
    public string? GrandparentRatingKey { get; init; }

    /// <summary>Gets the title of the season of an episode, or of the show of a season.</summary>
    public string? ParentTitle { get; init; }

    /// <summary>Gets the title of the show of an episode.</summary>
    public string? GrandparentTitle { get; init; }

    /// <summary>Gets the id of the library section.</summary>
    [JsonPropertyName("librarySectionID")]
    public int? LibrarySectionId { get; init; }

    /// <summary>Gets the name of the library section.</summary>
    public string? LibrarySectionTitle { get; init; }

    /// <summary>Gets the ids in other catalogs (IMDb, TMDB, TVDB).</summary>
    [JsonPropertyName("Guid")]
    public IReadOnlyList<PlexGuid> Guids
    {
        get => _guids ?? [];
        init => _guids = value;
    }

    /// <summary>Gets the genres.</summary>
    [JsonPropertyName("Genre")]
    public IReadOnlyList<PlexTag> Genres
    {
        get => _genres ?? [];
        init => _genres = value;
    }

    /// <summary>Gets the countries.</summary>
    [JsonPropertyName("Country")]
    public IReadOnlyList<PlexTag> Countries
    {
        get => _countries ?? [];
        init => _countries = value;
    }

    /// <summary>Gets the directors.</summary>
    [JsonPropertyName("Director")]
    public IReadOnlyList<PlexTag> Directors
    {
        get => _directors ?? [];
        init => _directors = value;
    }

    /// <summary>Gets the writers.</summary>
    [JsonPropertyName("Writer")]
    public IReadOnlyList<PlexTag> Writers
    {
        get => _writers ?? [];
        init => _writers = value;
    }

    /// <summary>Gets the actors, with the characters they play.</summary>
    [JsonPropertyName("Role")]
    public IReadOnlyList<PlexTag> Roles
    {
        get => _roles ?? [];
        init => _roles = value;
    }

    /// <summary>Gets the versions of the item, with their files.</summary>
    [JsonPropertyName("Media")]
    public IReadOnlyList<PlexMedia> Media
    {
        get => _media ?? [];
        init => _media = value;
    }

    /// <summary>Gets the id of the item in another catalog.</summary>
    /// <param name="catalog">The catalog: <c>imdb</c>, <c>tmdb</c> or <c>tvdb</c>.</param>
    /// <returns>The id without the catalog, such as <c>tt0021814</c>; <see langword="null" /> when there is none.</returns>
    public string? ExternalId(string catalog)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(catalog);
        var prefix = catalog.Trim().TrimEnd(':', '/') + "://";
        var guid = Guids.FirstOrDefault(g => g.Id.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
        return guid?.Id[prefix.Length..];
    }
}
