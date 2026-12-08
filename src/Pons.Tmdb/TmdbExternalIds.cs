namespace Pons.Tmdb;

/// <summary>The ids of a movie or series in other catalogs.</summary>
public sealed record TmdbExternalIds
{
    /// <summary>Gets the IMDb id, such as <c>tt0021814</c>.</summary>
    public string? ImdbId { get; init; }

    /// <summary>Gets the TVDB id of a series.</summary>
    public int? TvdbId { get; init; }

    /// <summary>Gets the Wikidata id, such as <c>Q279378</c>.</summary>
    public string? WikidataId { get; init; }

    /// <summary>Gets the Facebook name.</summary>
    public string? FacebookId { get; init; }

    /// <summary>Gets the Instagram name.</summary>
    public string? InstagramId { get; init; }

    /// <summary>Gets the X (Twitter) name.</summary>
    public string? TwitterId { get; init; }
}
