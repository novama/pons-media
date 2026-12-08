namespace Pons.Tmdb;

/// <summary>What else <see cref="TmdbClient.GetMovieAsync(int, TmdbMovieExtras, System.Threading.CancellationToken)" /> brings in the same request.</summary>
[Flags]
public enum TmdbMovieExtras
{
    /// <summary>The details and the external ids only.</summary>
    None = 0,

    /// <summary>The cast and crew, in <see cref="TmdbMovie.Credits" />.</summary>
    Credits = 1,

    /// <summary>
    ///     The images, in <see cref="TmdbMovie.Images" />: in the language of the settings, in English and without
    ///     text; in every language when no language is set.
    /// </summary>
    Images = 2,

    /// <summary>The other titles, in <see cref="TmdbMovie.AlternativeTitles" />.</summary>
    AlternativeTitles = 4,

    /// <summary>The translations, in <see cref="TmdbMovie.Translations" />.</summary>
    Translations = 8,

    /// <summary>The releases and certifications by country, in <see cref="TmdbMovie.ReleaseDates" />.</summary>
    ReleaseDates = 16,
}
