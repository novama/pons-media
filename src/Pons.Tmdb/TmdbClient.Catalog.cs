using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

public sealed partial class TmdbClient
{
    /// <summary>Reads /certification/movie/list using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbCertifications> CoreGetMovieCertificationsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = "certification/movie/list";

        return GetV3Async(path, "/certification/movie/list", parameters,
                    TmdbJsonContext.Default.TmdbCertifications, cancellationToken);
    }

    /// <summary>Reads /certification/tv/list using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbCertifications> CoreGetTvCertificationsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = "certification/tv/list";

        return GetV3Async(path, "/certification/tv/list", parameters,
                    TmdbJsonContext.Default.TmdbCertifications, cancellationToken);
    }

    /// <summary>Reads /collection/{collection_id} using the documented v3 contract.</summary>
    /// <param name="collectionId">The collection id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbCollectionDetails> CoreGetCollectionAsync(int collectionId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(collectionId);
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"collection/{collectionId.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

        return GetV3Async(path, "/collection/{collection_id}", parameters,
                    TmdbJsonContext.Default.TmdbCollectionDetails, cancellationToken);
    }

    /// <summary>Reads /collection/{collection_id}/images using the documented v3 contract.</summary>
    /// <param name="collectionId">The collection id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbImages> CoreGetCollectionImagesAsync(int collectionId, TmdbImagesQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(collectionId);
        var parameters = (query ?? new TmdbImagesQuery()).ToParameters(_options.Language);
        var path = $"collection/{collectionId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/images";

        return GetV3Async(path, "/collection/{collection_id}/images", parameters,
                    TmdbJsonContext.Default.TmdbImages, cancellationToken);
    }

    /// <summary>Reads /collection/{collection_id}/translations using the documented v3 contract.</summary>
    /// <param name="collectionId">The collection id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbTranslations> CoreGetCollectionTranslationsAsync(int collectionId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(collectionId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"collection/{collectionId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/translations";

        return GetV3Async(path, "/collection/{collection_id}/translations", parameters,
                    TmdbJsonContext.Default.TmdbTranslations, cancellationToken);
    }

    /// <summary>Reads /company/{company_id} using the documented v3 contract.</summary>
    /// <param name="companyId">The company id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbCompany> CoreGetCompanyAsync(int companyId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(companyId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"company/{companyId.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

        return GetV3Async(path, "/company/{company_id}", parameters,
                    TmdbJsonContext.Default.TmdbCompany, cancellationToken);
    }

    /// <summary>Reads /company/{company_id}/alternative_names using the documented v3 contract.</summary>
    /// <param name="companyId">The company id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbCompanyAlternativeNamesResponse> CoreGetCompanyAlternativeNamesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(companyId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"company/{companyId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/alternative_names";

        return GetV3Async(path, "/company/{company_id}/alternative_names", parameters,
                    TmdbJsonContext.Default.TmdbCompanyAlternativeNamesResponse, cancellationToken);
    }

    /// <summary>Reads /company/{company_id}/images using the documented v3 contract.</summary>
    /// <param name="companyId">The company id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbImages> CoreGetCompanyImagesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(companyId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"company/{companyId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/images";

        return GetV3Async(path, "/company/{company_id}/images", parameters,
                    TmdbJsonContext.Default.TmdbImages, cancellationToken);
    }

    /// <summary>Reads /configuration/countries using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<IReadOnlyList<TmdbCountry>> CoreGetCountriesAsync(TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = "configuration/countries";

        return GetV3Async(path, "/configuration/countries", parameters,
                    TmdbJsonContext.Default.IReadOnlyListTmdbCountry, cancellationToken);
    }

    /// <summary>Reads /configuration/jobs using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<IReadOnlyList<TmdbDepartment>> CoreGetJobsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = "configuration/jobs";

        return GetV3Async(path, "/configuration/jobs", parameters,
                    TmdbJsonContext.Default.IReadOnlyListTmdbDepartment, cancellationToken);
    }

    /// <summary>Reads /configuration/languages using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<IReadOnlyList<TmdbLanguage>> CoreGetLanguagesAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = "configuration/languages";

        return GetV3Async(path, "/configuration/languages", parameters,
                    TmdbJsonContext.Default.IReadOnlyListTmdbLanguage, cancellationToken);
    }

    /// <summary>Reads /configuration/primary_translations using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<IReadOnlyList<string>> CoreGetPrimaryTranslationsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = "configuration/primary_translations";

        return GetV3Async(path, "/configuration/primary_translations", parameters,
                    TmdbJsonContext.Default.IReadOnlyListstring, cancellationToken);
    }

    /// <summary>Reads /configuration/timezones using the documented v3 contract.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<IReadOnlyList<TmdbTimezone>> CoreGetTimezonesAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = "configuration/timezones";

        return GetV3Async(path, "/configuration/timezones", parameters,
                    TmdbJsonContext.Default.IReadOnlyListTmdbTimezone, cancellationToken);
    }

    /// <summary>Reads /credit/{credit_id} using the documented v3 contract.</summary>
    /// <param name="creditId">The credit id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbCreditResponse> CoreGetCreditAsync(string creditId, TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        TmdbRequestValidation.PathSegment(creditId, nameof(creditId));
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = $"credit/{Uri.EscapeDataString(creditId)}";

        return GetV3Async(path, "/credit/{credit_id}", parameters,
                    TmdbJsonContext.Default.TmdbCreditResponse, cancellationToken);
    }

    /// <summary>Reads /genre/movie/list using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbMovieGenresResponse> CoreGetMovieGenresWithOptionsAsync(TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = "genre/movie/list";

        return GetV3Async(path, "/genre/movie/list", parameters,
                    TmdbJsonContext.Default.TmdbMovieGenresResponse, cancellationToken);
    }

    /// <summary>Reads /genre/tv/list using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbTvGenresResponse> CoreGetTvGenresWithOptionsAsync(TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = "genre/tv/list";

        return GetV3Async(path, "/genre/tv/list", parameters,
                    TmdbJsonContext.Default.TmdbTvGenresResponse, cancellationToken);
    }

    /// <summary>Reads /keyword/{keyword_id} using the documented v3 contract.</summary>
    /// <param name="keywordId">The keyword id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbKeyword> CoreGetKeywordAsync(int keywordId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(keywordId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"keyword/{keywordId.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

        return GetV3Async(path, "/keyword/{keyword_id}", parameters,
                    TmdbJsonContext.Default.TmdbKeyword, cancellationToken);
    }

    /// <summary>Reads /keyword/{keyword_id}/movies using the documented v3 contract.</summary>
    /// <param name="keywordId">The keyword id.</param>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <remarks>Deprecated upstream. Prefer DiscoverMoviesAsync with WithKeywords.</remarks>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbPage<TmdbMovieResult>> CoreGetKeywordMoviesAsync(string keywordId, TmdbKeywordMoviesQuery? query = null, CancellationToken cancellationToken = default)
    {
        TmdbRequestValidation.PathSegment(keywordId, nameof(keywordId));
        var parameters = (query ?? new TmdbKeywordMoviesQuery()).ToParameters(_options.Language);
        var path = $"keyword/{Uri.EscapeDataString(keywordId)}/movies";

        return GetV3Async(path, "/keyword/{keyword_id}/movies", parameters,
                    TmdbJsonContext.Default.TmdbPageTmdbMovieResult, cancellationToken);
    }

    /// <summary>Reads /network/{network_id} using the documented v3 contract.</summary>
    /// <param name="networkId">The network id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbNetwork> CoreGetNetworkAsync(int networkId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(networkId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"network/{networkId.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

        return GetV3Async(path, "/network/{network_id}", parameters,
                    TmdbJsonContext.Default.TmdbNetwork, cancellationToken);
    }

    /// <summary>Reads /network/{network_id}/alternative_names using the documented v3 contract.</summary>
    /// <param name="networkId">The network id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbNetworkAlternativeNamesResponse> CoreGetNetworkAlternativeNamesAsync(int networkId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(networkId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"network/{networkId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/alternative_names";

        return GetV3Async(path, "/network/{network_id}/alternative_names", parameters,
                    TmdbJsonContext.Default.TmdbNetworkAlternativeNamesResponse, cancellationToken);
    }

    /// <summary>Reads /network/{network_id}/images using the documented v3 contract.</summary>
    /// <param name="networkId">The network id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbImages> CoreGetNetworkImagesAsync(int networkId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(networkId);
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"network/{networkId.ToString(System.Globalization.CultureInfo.InvariantCulture)}/images";

        return GetV3Async(path, "/network/{network_id}/images", parameters,
                    TmdbJsonContext.Default.TmdbImages, cancellationToken);
    }

    /// <summary>Reads /review/{review_id} using the documented v3 contract.</summary>
    /// <param name="reviewId">The review id.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbReview> CoreGetReviewAsync(string reviewId, CancellationToken cancellationToken = default)
    {
        TmdbRequestValidation.PathSegment(reviewId, nameof(reviewId));
        IReadOnlyList<KeyValuePair<string, string>> parameters = [];
        var path = $"review/{Uri.EscapeDataString(reviewId)}";

        return GetV3Async(path, "/review/{review_id}", parameters,
                    TmdbJsonContext.Default.TmdbReview, cancellationToken);
    }

    /// <summary>Reads /watch/providers/regions using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbRegions> CoreGetWatchRegionsAsync(TmdbLanguageQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbLanguageQuery()).ToParameters(_options.Language);
        var path = "watch/providers/regions";

        return GetV3Async(path, "/watch/providers/regions", parameters,
                    TmdbJsonContext.Default.TmdbRegions, cancellationToken);
    }

    /// <summary>Reads /watch/providers/movie using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbProviderCatalog> CoreGetMovieWatchProviderListAsync(TmdbMovieWatchProviderListQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbMovieWatchProviderListQuery()).ToParameters(_options.Language);
        var path = "watch/providers/movie";

        return GetV3Async(path, "/watch/providers/movie", parameters,
                    TmdbJsonContext.Default.TmdbProviderCatalog, cancellationToken);
    }

    /// <summary>Reads /watch/providers/tv using the documented v3 contract.</summary>
    /// <param name="query">The catalog query parameters.</param>
    /// <param name="cancellationToken">Cancels the HTTP request and body read.</param>
    /// <returns>The documented response. HTTP errors, including 404, throw TmdbException.</returns>
    private Task<TmdbProviderCatalog> CoreGetTvWatchProviderListAsync(TmdbMovieWatchProviderListQuery? query = null, CancellationToken cancellationToken = default)
    {
        var parameters = (query ?? new TmdbMovieWatchProviderListQuery()).ToParameters(_options.Language);
        var path = "watch/providers/tv";

        return GetV3Async(path, "/watch/providers/tv", parameters,
                    TmdbJsonContext.Default.TmdbProviderCatalog, cancellationToken);
    }
}
