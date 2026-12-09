using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json.Serialization.Metadata;
using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Options;
using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

/// <summary>
///     Client for the TMDB API v3 endpoints that identify and describe movies and series, authenticated with a Read
///     Access Token.
/// </summary>
/// <remarks>
///     A resource that does not exist (HTTP 404) is <see langword="null" />; any other error throws
///     <see cref="TmdbException" />. Retries belong to the <see cref="HttpClient" /> pipeline, as
///     <c>AddTmdb</c> sets them up.
///     Response bodies have a separate deadline set by <see cref="TmdbOptions.ResponseBodyTimeout" />.
///     A body deadline or caller cancellation throws <see cref="OperationCanceledException" />; partially read
///     bodies are not retried.
/// </remarks>
/// <param name="httpClient">The HTTP client; its base address is not used.</param>
/// <param name="options">The settings.</param>
public sealed class TmdbClient(HttpClient httpClient, IOptions<TmdbOptions> options)
{
    /// <summary>The name of the <see cref="HttpClient" /> this client uses, to configure its resilience pipeline.</summary>
    public const string HttpClientName = "Pons.Tmdb";

    private readonly TmdbOptions _options = (options ?? throw new ArgumentNullException(nameof(options))).Value;

    /// <summary>Searches movies by title.</summary>
    /// <param name="query">The title.</param>
    /// <param name="year">A year that ranks matches of that year first; TMDB still returns others.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>One page of results.</returns>
    public async Task<TmdbPage<TmdbMovieResult>> SearchMoviesAsync(string query, int? year = null, int page = 1,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        var results = await GetAsync(Path("search/movie", true, ("query", query), ("year", Number(year)),
                ("include_adult", "false"), ("page", PageNumber(page))), TmdbJsonContext.Default.TmdbPageTmdbMovieResult,
                cancellationToken)
            .ConfigureAwait(false);
        return results ?? new TmdbPage<TmdbMovieResult> { Page = page };
    }

    /// <summary>Searches series by name.</summary>
    /// <param name="query">The name.</param>
    /// <param name="firstAirYear">The year the series started, when known.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>One page of results.</returns>
    public async Task<TmdbPage<TmdbTvResult>> SearchTvAsync(string query, int? firstAirYear = null, int page = 1,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
        var results = await GetAsync(Path("search/tv", true, ("query", query),
                ("first_air_date_year", Number(firstAirYear)), ("include_adult", "false"), ("page", PageNumber(page))),
                TmdbJsonContext.Default.TmdbPageTmdbTvResult, cancellationToken)
            .ConfigureAwait(false);
        return results ?? new TmdbPage<TmdbTvResult> { Page = page };
    }

    /// <summary>Finds movies and series by an IMDb or TVDb id.</summary>
    /// <param name="externalId">The id, such as <c>tt0021814</c> or <c>81189</c>.</param>
    /// <param name="externalSource">The catalog: <c>imdb_id</c> or <c>tvdb_id</c>.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The movies and series with that id.</returns>
    public async Task<TmdbFindResult> FindAsync(string externalId, string externalSource,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(externalId);
        ArgumentException.ThrowIfNullOrWhiteSpace(externalSource);
        var found = await GetAsync(
                Path($"find/{Uri.EscapeDataString(externalId)}", true, ("external_source", externalSource)),
                TmdbJsonContext.Default.TmdbFindResult, cancellationToken)
            .ConfigureAwait(false);
        return found ?? new TmdbFindResult();
    }

    /// <summary>Gets a movie with its external ids.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The movie, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbMovie?> GetMovieAsync(int id, CancellationToken cancellationToken) =>
        GetMovieAsync(id, TmdbMovieExtras.None, cancellationToken);

    /// <summary>Gets a movie with its external ids and the extras asked, in one request.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="extras">What else to bring: credits, images, other titles, translations, release dates.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The movie, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbMovie?> GetMovieAsync(int id, TmdbMovieExtras extras = TmdbMovieExtras.None,
        CancellationToken cancellationToken = default) =>
        GetAsync(Path($"movie/{Number(id)}", true, Append(extras.HasFlag(TmdbMovieExtras.Credits),
                extras.HasFlag(TmdbMovieExtras.Images), extras.HasFlag(TmdbMovieExtras.AlternativeTitles),
                extras.HasFlag(TmdbMovieExtras.Translations), (extras.HasFlag(TmdbMovieExtras.ReleaseDates), "release_dates"))),
            TmdbJsonContext.Default.TmdbMovie, cancellationToken);

    /// <summary>Gets a series with its external ids.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The series, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbTv?> GetTvAsync(int id, CancellationToken cancellationToken) =>
        GetTvAsync(id, TmdbTvExtras.None, cancellationToken);

    /// <summary>Gets a series with its external ids and the extras asked, in one request.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="extras">What else to bring: credits, images, other titles, translations, ratings.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The series, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbTv?> GetTvAsync(int id, TmdbTvExtras extras = TmdbTvExtras.None,
        CancellationToken cancellationToken = default) =>
        GetAsync(Path($"tv/{Number(id)}", true, Append(extras.HasFlag(TmdbTvExtras.Credits),
                extras.HasFlag(TmdbTvExtras.Images), extras.HasFlag(TmdbTvExtras.AlternativeTitles),
                extras.HasFlag(TmdbTvExtras.Translations), (extras.HasFlag(TmdbTvExtras.ContentRatings), "content_ratings"))),
            TmdbJsonContext.Default.TmdbTv, cancellationToken);

    /// <summary>Gets the cast and crew of a movie.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The credits, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbCredits?> GetMovieCreditsAsync(int id, CancellationToken cancellationToken = default) =>
        GetAsync(Path($"movie/{Number(id)}/credits", true), TmdbJsonContext.Default.TmdbCredits, cancellationToken);

    /// <summary>Gets the cast and crew of the latest season of a series.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The credits, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbCredits?> GetTvCreditsAsync(int id, CancellationToken cancellationToken = default) =>
        GetAsync(Path($"tv/{Number(id)}/credits", true), TmdbJsonContext.Default.TmdbCredits, cancellationToken);

    /// <summary>Gets the ids of a movie in other catalogs (IMDb, Wikidata, social networks).</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The ids, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbExternalIds?> GetMovieExternalIdsAsync(int id, CancellationToken cancellationToken = default) =>
        GetAsync(Path($"movie/{Number(id)}/external_ids", false), TmdbJsonContext.Default.TmdbExternalIds,
            cancellationToken);

    /// <summary>Gets the ids of a series in other catalogs (IMDb, TVDB, Wikidata, social networks).</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The ids, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbExternalIds?> GetTvExternalIdsAsync(int id, CancellationToken cancellationToken = default) =>
        GetAsync(Path($"tv/{Number(id)}/external_ids", false), TmdbJsonContext.Default.TmdbExternalIds,
            cancellationToken);

    /// <summary>Gets the titles of a movie in other countries.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The titles, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbAlternativeTitles?> GetMovieAlternativeTitlesAsync(int id,
        CancellationToken cancellationToken = default) =>
        GetAsync(Path($"movie/{Number(id)}/alternative_titles", false), TmdbJsonContext.Default.TmdbAlternativeTitles,
            cancellationToken);

    /// <summary>Gets the titles of a series in other countries.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The titles, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbAlternativeTitles?> GetTvAlternativeTitlesAsync(int id,
        CancellationToken cancellationToken = default) =>
        GetAsync(Path($"tv/{Number(id)}/alternative_titles", false), TmdbJsonContext.Default.TmdbAlternativeTitles,
            cancellationToken);

    /// <summary>Gets the title, synopsis and tagline of a movie in every language it is translated to.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The translations, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbTranslations?> GetMovieTranslationsAsync(int id, CancellationToken cancellationToken = default) =>
        GetAsync(Path($"movie/{Number(id)}/translations", false), TmdbJsonContext.Default.TmdbTranslations,
            cancellationToken);

    /// <summary>Gets the name, synopsis and tagline of a series in every language it is translated to.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The translations, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbTranslations?> GetTvTranslationsAsync(int id, CancellationToken cancellationToken = default) =>
        GetAsync(Path($"tv/{Number(id)}/translations", false), TmdbJsonContext.Default.TmdbTranslations,
            cancellationToken);

    /// <summary>Gets the releases of a movie by country, with their certifications (such as <c>PG-13</c>).</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The releases, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbReleaseDates?> GetMovieReleaseDatesAsync(int id, CancellationToken cancellationToken = default) =>
        GetAsync(Path($"movie/{Number(id)}/release_dates", false), TmdbJsonContext.Default.TmdbReleaseDates,
            cancellationToken);

    /// <summary>Gets the ratings of a series by country (such as <c>TV-MA</c>).</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The ratings, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbContentRatings?> GetTvContentRatingsAsync(int id, CancellationToken cancellationToken = default) =>
        GetAsync(Path($"tv/{Number(id)}/content_ratings", false), TmdbJsonContext.Default.TmdbContentRatings,
            cancellationToken);

    /// <summary>Gets one episode of a series.</summary>
    /// <param name="seriesId">The TMDB id of the series.</param>
    /// <param name="season">The season number.</param>
    /// <param name="episode">The episode number within its season.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The episode, or <see langword="null" /> when it does not exist.</returns>
    public Task<TmdbEpisode?> GetEpisodeAsync(int seriesId, int season, int episode,
        CancellationToken cancellationToken = default) =>
        GetAsync(Path($"tv/{Number(seriesId)}/season/{Number(season)}/episode/{Number(episode)}", true),
            TmdbJsonContext.Default.TmdbEpisode, cancellationToken);

    /// <summary>Gets one season of a series with all its episodes.</summary>
    /// <param name="seriesId">The TMDB id of the series.</param>
    /// <param name="season">The season number; 0 for specials.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The season, or <see langword="null" /> when it does not exist.</returns>
    public Task<TmdbSeason?> GetSeasonAsync(int seriesId, int season, CancellationToken cancellationToken = default) =>
        GetAsync(Path($"tv/{Number(seriesId)}/season/{Number(season)}", true),
            TmdbJsonContext.Default.TmdbSeason, cancellationToken);

    /// <summary>Gets the posters, backdrops and logos of a movie, in every language.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The images, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbImages?> GetMovieImagesAsync(int id, CancellationToken cancellationToken = default) =>
        GetAsync(Path($"movie/{Number(id)}/images", false), TmdbJsonContext.Default.TmdbImages, cancellationToken);

    /// <summary>Gets the posters, backdrops and logos of a series, in every language.</summary>
    /// <param name="id">The TMDB id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The images, or <see langword="null" /> when the id does not exist.</returns>
    public Task<TmdbImages?> GetTvImagesAsync(int id, CancellationToken cancellationToken = default) =>
        GetAsync(Path($"tv/{Number(id)}/images", false), TmdbJsonContext.Default.TmdbImages, cancellationToken);

    /// <summary>Gets the movie genres, named in the requested language.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The genres.</returns>
    public async Task<IReadOnlyList<TmdbGenre>> GetMovieGenresAsync(CancellationToken cancellationToken = default) =>
        (await GetAsync(Path("genre/movie/list", true), TmdbJsonContext.Default.TmdbGenreList, cancellationToken)
            .ConfigureAwait(false))?.Genres ?? [];

    /// <summary>Gets the series genres, named in the requested language.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The genres.</returns>
    public async Task<IReadOnlyList<TmdbGenre>> GetTvGenresAsync(CancellationToken cancellationToken = default) =>
        (await GetAsync(Path("genre/tv/list", true), TmdbJsonContext.Default.TmdbGenreList, cancellationToken)
            .ConfigureAwait(false))?.Genres ?? [];

    /// <summary>Gets the configuration of the API: where the images are and in what sizes.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The configuration. It changes rarely: keep it for days rather than asking for it on every image.</returns>
    /// <exception cref="TmdbException">TMDB answered with an error.</exception>
    public async Task<TmdbConfiguration> GetConfigurationAsync(CancellationToken cancellationToken = default) =>
        await GetAsync(Path("configuration", false), TmdbJsonContext.Default.TmdbConfiguration, cancellationToken)
            .ConfigureAwait(false)
        ?? throw new TmdbException(HttpStatusCode.NotFound, "TMDB answered 404 for 'configuration'.");

    private (string Name, string? Value)[] Append(bool credits, bool images, bool alternativeTitles, bool translations,
        (bool Wanted, string Name) ratings)
    {
        string?[] parts =
        [
            "external_ids", credits ? "credits" : null, images ? "images" : null,
            alternativeTitles ? "alternative_titles" : null, translations ? "translations" : null,
            ratings.Wanted ? ratings.Name : null,
        ];
        var language = string.IsNullOrWhiteSpace(_options.Language) ? null : _options.Language.Split('-')[0];
        return
        [
            ("append_to_response", string.Join(',', parts.OfType<string>())),
            ("include_image_language", images && language is not null ? $"{language},en,null" : null),
        ];
    }

    private string Path(string path, bool withLanguage, params (string Name, string? Value)[] query)
    {
        var builder = new StringBuilder(path);
        var separator = '?';
        foreach (var (name, value) in withLanguage ? query.Append(("language", _options.Language)) : query)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            builder.Append(separator).Append(name).Append('=').Append(Uri.EscapeDataString(value));
            separator = '&';
        }

        return builder.ToString();
    }

    private async Task<T?> GetAsync<T>(string path, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken)
        where T : class
    {
        var baseAddress = _options.BaseAddress.AbsoluteUri.EndsWith('/')
            ? _options.BaseAddress
            : new Uri(_options.BaseAddress.AbsoluteUri + "/");
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(baseAddress, path));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.AccessToken);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead,
            cancellationToken).ConfigureAwait(false);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        using var bodyTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        bodyTimeout.CancelAfter(_options.ResponseBodyTimeout);
        if (!response.IsSuccessStatusCode)
        {
            throw new TmdbException(response.StatusCode,
                $"TMDB answered {(int)response.StatusCode} for '{path.Split('?')[0]}': " +
                await ErrorMessageAsync(response, bodyTimeout.Token).ConfigureAwait(false));
        }

        try
        {
            return await response.Content.ReadFromJsonAsync(typeInfo, bodyTimeout.Token).ConfigureAwait(false)
                   ?? throw new TmdbException($"TMDB answered an empty body for '{path.Split('?')[0]}'.");
        }
        catch (JsonException e)
        {
            throw new TmdbException($"TMDB answered a body that is not valid for '{path.Split('?')[0]}'.", e);
        }
    }

    private static async Task<string> ErrorMessageAsync(HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        try
        {
            var error = await response.Content.ReadFromJsonAsync(TmdbJsonContext.Default.TmdbError, cancellationToken)
                .ConfigureAwait(false);
            return error?.StatusMessage ?? response.ReasonPhrase ?? "no message";
        }
        catch (JsonException)
        {
            return response.ReasonPhrase ?? "no message";
        }
    }

    private static string? Number(int? value) => value?.ToString(CultureInfo.InvariantCulture);

    private static string? PageNumber(int page) => page == 1 ? null : Number(page);
}
