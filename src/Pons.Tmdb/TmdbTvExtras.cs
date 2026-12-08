namespace Pons.Tmdb;

/// <summary>What else <see cref="TmdbClient.GetTvAsync(int, TmdbTvExtras, System.Threading.CancellationToken)" /> brings in the same request.</summary>
[Flags]
public enum TmdbTvExtras
{
    /// <summary>The details and the external ids only.</summary>
    None = 0,

    /// <summary>The cast and crew of the latest season, in <see cref="TmdbTv.Credits" />.</summary>
    Credits = 1,

    /// <summary>
    ///     The images, in <see cref="TmdbTv.Images" />: in the language of the settings, in English and without
    ///     text; in every language when no language is set.
    /// </summary>
    Images = 2,

    /// <summary>The other titles, in <see cref="TmdbTv.AlternativeTitles" />.</summary>
    AlternativeTitles = 4,

    /// <summary>The translations, in <see cref="TmdbTv.Translations" />.</summary>
    Translations = 8,

    /// <summary>The ratings by country, in <see cref="TmdbTv.ContentRatings" />.</summary>
    ContentRatings = 16,
}
