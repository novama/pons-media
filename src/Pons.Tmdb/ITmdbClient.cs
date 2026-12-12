namespace Pons.Tmdb;

/// <summary>Describes the operations supported by the Tmdb client.</summary>
public partial interface ITmdbClient
{
    /// <summary>Searches movies by title.</summary>
    /// <param name="query">The title.</param>
    /// <param name="year">A year that ranks matches of that year first; TMDB still returns others.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>One page of results.</returns>
    Task<TmdbPage<TmdbMovieResult>> SearchMoviesAsync(string query, int? year = null, int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>Searches series by name.</summary>
    /// <param name="query">The name.</param>
    /// <param name="firstAirYear">The year the series started, when known.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>One page of results.</returns>
    Task<TmdbPage<TmdbTvResult>> SearchTvAsync(string query, int? firstAirYear = null, int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>Finds movies and series by an IMDb or TVDb id.</summary>
    /// <param name="externalId">The id, such as <c>tt0021814</c> or <c>81189</c>.</param>
    /// <param name="externalSource">The catalog: <c>imdb_id</c> or <c>tvdb_id</c>.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The movies and series with that id.</returns>
    Task<TmdbFindResult> FindAsync(string externalId, string externalSource,
        CancellationToken cancellationToken = default);

    /// <summary>Gets a movie with its external ids.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The movie, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbMovie?> GetMovieAsync(int id, CancellationToken cancellationToken);

    /// <summary>Gets a movie with its external ids and the extras asked, in one request.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="extras">What else to bring: credits, images, other titles, translations, release dates.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The movie, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbMovie?> GetMovieAsync(int id, TmdbMovieExtras extras = TmdbMovieExtras.None,
        CancellationToken cancellationToken = default);

    /// <summary>Gets a series with its external ids.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The series, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbTv?> GetTvAsync(int id, CancellationToken cancellationToken);

    /// <summary>Gets a series with its external ids and the extras asked, in one request.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="extras">What else to bring: credits, images, other titles, translations, ratings.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The series, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbTv?> GetTvAsync(int id, TmdbTvExtras extras = TmdbTvExtras.None,
        CancellationToken cancellationToken = default);

    /// <summary>Gets the cast and crew of a movie.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The credits, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbCredits?> GetMovieCreditsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets the cast and crew of the latest season of a series.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The credits, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbCredits?> GetTvCreditsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets the ids of a movie in other catalogs (IMDb, Wikidata, social networks).</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The ids, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbExternalIds?> GetMovieExternalIdsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets the ids of a series in other catalogs (IMDb, TVDB, Wikidata, social networks).</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The ids, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbExternalIds?> GetTvExternalIdsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets the titles of a movie in other countries.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The titles, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbAlternativeTitles?> GetMovieAlternativeTitlesAsync(int id,
        CancellationToken cancellationToken = default);

    /// <summary>Gets the titles of a series in other countries.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The titles, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbAlternativeTitles?> GetTvAlternativeTitlesAsync(int id,
        CancellationToken cancellationToken = default);

    /// <summary>Gets the title, synopsis and tagline of a movie in every language it is translated to.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The translations, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbTranslations?> GetMovieTranslationsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets the name, synopsis and tagline of a series in every language it is translated to.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The translations, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbTranslations?> GetTvTranslationsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets the releases of a movie by country, with their certifications (such as <c>PG-13</c>).</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The releases, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbReleaseDates?> GetMovieReleaseDatesAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets the ratings of a series by country (such as <c>TV-MA</c>).</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The ratings, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbContentRatings?> GetTvContentRatingsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets one episode of a series.</summary>
    /// <param name="seriesId">The TMDB id of the series.</param>
    /// <param name="season">The season number.</param>
    /// <param name="episode">The episode number within its season.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The episode, or <see langword="null" /> when it does not exist.</returns>
    Task<TmdbEpisode?> GetEpisodeAsync(int seriesId, int season, int episode,
        CancellationToken cancellationToken = default);

    /// <summary>Gets one season of a series with all its episodes.</summary>
    /// <param name="seriesId">The TMDB id of the series.</param>
    /// <param name="season">The season number; 0 for specials.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The season, or <see langword="null" /> when it does not exist.</returns>
    Task<TmdbSeason?> GetSeasonAsync(int seriesId, int season, CancellationToken cancellationToken = default);

    /// <summary>Gets the posters, backdrops and logos of a movie, in every language.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The images, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbImages?> GetMovieImagesAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets the posters, backdrops and logos of a series, in every language.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The images, or <see langword="null" /> when the id does not exist.</returns>
    Task<TmdbImages?> GetTvImagesAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets the movie genres, named in the requested language.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The genres.</returns>
    Task<IReadOnlyList<TmdbGenre>> GetMovieGenresAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets the series genres, named in the requested language.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The genres.</returns>
    Task<IReadOnlyList<TmdbGenre>> GetTvGenresAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets the configuration of the API: where the images are and in what sizes.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The configuration. It changes rarely: keep it for days rather than asking for it on every image.</returns>
    /// <exception cref="TmdbException">TMDB answered with an error.</exception>
    Task<TmdbConfiguration> GetConfigurationAsync(CancellationToken cancellationToken = default);
}
