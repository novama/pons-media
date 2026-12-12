namespace Pons.Tmdb;

public partial interface ITmdbClient
{
    /// <summary>Reads /person/changes using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbChangedItem>> GetPersonChangeListAsync(TmdbChangesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /person/popular using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbPersonResult>> GetPopularPeopleAsync(TmdbPageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /person/{person_id} using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPerson> GetPersonAsync(int personId, TmdbDetailsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /person/{person_id}/changes using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbChanges> GetPersonChangesAsync(int personId, TmdbChangesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /person/{person_id}/combined_credits using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPersonCredits> GetPersonCombinedCreditsAsync(string personId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /person/{person_id}/external_ids using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbExternalIds> GetPersonExternalIdsAsync(int personId, CancellationToken cancellationToken = default);

    /// <summary>Reads /person/{person_id}/images using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbImages> GetPersonImagesAsync(int personId, CancellationToken cancellationToken = default);

    /// <summary>Reads /person/latest using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPerson> GetLatestPersonAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads /person/{person_id}/movie_credits using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPersonCredits> GetPersonMovieCreditsAsync(int personId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /person/{person_id}/tv_credits using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPersonCredits> GetPersonTvCreditsAsync(int personId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /person/{person_id}/tagged_images using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbPage<TmdbTaggedImage>> GetPersonTaggedImagesAsync(int personId, TmdbPaginationQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Reads /person/{person_id}/translations using the documented v3 contract.</summary>
    /// <param name="personId">The person id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    Task<TmdbTranslations> GetPersonTranslationsAsync(int personId, CancellationToken cancellationToken = default);
}
