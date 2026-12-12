using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

public sealed partial class TmdbClient
{
    /// <summary>Reads /person/changes using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    public Task<TmdbPage<TmdbChangedItem>> GetPersonChangeListAsync(TmdbChangesQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbChangesQuery()).ToParameters(_options.Language);
        var path = "person/changes";

        return GetV3Async(path, "/person/changes", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbChangedItem, cancellationToken);
    }

    /// <summary>Reads /person/popular using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    public Task<TmdbPage<TmdbPersonResult>> GetPopularPeopleAsync(TmdbPageQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbPageQuery()).ToParameters(_options.Language);
        var path = "person/popular";

        return GetV3Async(path, "/person/popular", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbPersonResult, cancellationToken);
    }

    /// <summary>Reads /person/{person_id} using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    public Task<TmdbPerson> GetPersonAsync(int personId, TmdbDetailsQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(personId);
        var parameters = (query ?? new TmdbDetailsQuery()).ToParameters(_options.Language);
        var path = $"person/{personId.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

        return GetV3Async(path, "/person/{person_id}", parameters,
                    TmdbJsonContext.Default.TmdbPerson, cancellationToken);
    }

    /// <summary>Reads /person/{person_id}/changes using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    public Task<TmdbChanges> GetPersonChangesAsync(int personId, TmdbChangesQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(personId);
        var parameters = (query ?? new TmdbChangesQuery()).ToParameters(_options.Language);
        var path = $"person/{personId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/changes";

        return GetV3Async(path, "/person/{person_id}/changes", parameters,
                    TmdbJsonContext.Default.TmdbChanges, cancellationToken);
    }

    /// <summary>Reads /person/{person_id}/combined_credits using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    public Task<TmdbPersonCredits> GetPersonCombinedCreditsAsync(string personId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        TmdbRequestValidation.PathSegment(personId, nameof(personId));
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"person/{Uri.EscapeDataString(personId)}/combined_credits";

        return GetV3Async(path, "/person/{person_id}/combined_credits", parameters,
                    TmdbJsonContext.Default.TmdbPersonCredits, cancellationToken);
    }

    /// <summary>Reads /person/{person_id}/external_ids using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    public Task<TmdbExternalIds> GetPersonExternalIdsAsync(int personId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(personId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"person/{personId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/external_ids";

        return GetV3Async(path, "/person/{person_id}/external_ids", parameters,
                    TmdbJsonContext.Default.TmdbExternalIds, cancellationToken);
    }

    /// <summary>Reads /person/{person_id}/images using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    public Task<TmdbImages> GetPersonImagesAsync(int personId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(personId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"person/{personId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/images";

        return GetV3Async(path, "/person/{person_id}/images", parameters,
                    TmdbJsonContext.Default.TmdbImages, cancellationToken);
    }

    /// <summary>Reads /person/latest using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    public Task<TmdbPerson> GetLatestPersonAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = "person/latest";

        return GetV3Async(path, "/person/latest", parameters,
                    TmdbJsonContext.Default.TmdbPerson, cancellationToken);
    }

    /// <summary>Reads /person/{person_id}/movie_credits using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    public Task<TmdbPersonCredits> GetPersonMovieCreditsAsync(int personId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(personId);
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"person/{personId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/movie_credits";

        return GetV3Async(path, "/person/{person_id}/movie_credits", parameters,
                    TmdbJsonContext.Default.TmdbPersonCredits, cancellationToken);
    }

    /// <summary>Reads /person/{person_id}/tv_credits using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    public Task<TmdbPersonCredits> GetPersonTvCreditsAsync(int personId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(personId);
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"person/{personId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/tv_credits";

        return GetV3Async(path, "/person/{person_id}/tv_credits", parameters,
                    TmdbJsonContext.Default.TmdbPersonCredits, cancellationToken);
    }

    /// <summary>Reads /person/{person_id}/tagged_images using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    public Task<TmdbPage<TmdbTaggedImage>> GetPersonTaggedImagesAsync(int personId, TmdbPaginationQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(personId);
        var parameters = (query ?? new TmdbPaginationQuery()).ToParameters(_options.Language);
        var path = $"person/{personId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/tagged_images";

        return GetV3Async(path, "/person/{person_id}/tagged_images", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbTaggedImage, cancellationToken);
    }

    /// <summary>Reads /person/{person_id}/translations using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    public Task<TmdbTranslations> GetPersonTranslationsAsync(int personId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(personId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"person/{personId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/translations";

        return GetV3Async(path, "/person/{person_id}/translations", parameters,
                    TmdbJsonContext.Default.TmdbTranslations, cancellationToken);
    }
}
