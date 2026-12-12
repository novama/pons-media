using System.Globalization;
using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

/// <summary>Query parameters for TMDB v3 requests.</summary>
/// <remarks>Values apply only to this catalog request.</remarks>
public sealed record TmdbDiscoverMoviesQuery
{
    /// <summary>Gets use in conjunction with `region`.</summary>
    public string? Certification { get; init; }

    /// <summary>Gets use in conjunction with `region`.</summary>
    public string? CertificationGte { get; init; }

    /// <summary>Gets use in conjunction with `region`.</summary>
    public string? CertificationLte { get; init; }

    /// <summary>Gets use in conjunction with the `certification`, `certification.gte` and `certification.lte` filters.</summary>
    public string? CertificationCountry { get; init; }

    /// <summary>Gets include adult.</summary>
    public bool? IncludeAdult { get; init; }

    /// <summary>Gets include video.</summary>
    public bool? IncludeVideo { get; init; }

    /// <summary>Gets language.</summary>
    public string? Language { get; init; }

    /// <summary>Gets page.</summary>
    public int? Page { get; init; }

    /// <summary>Gets primary release year.</summary>
    public int? PrimaryReleaseYear { get; init; }

    /// <summary>Gets primary release date.gte.</summary>
    public DateOnly? PrimaryReleaseDateGte { get; init; }

    /// <summary>Gets primary release date.lte.</summary>
    public DateOnly? PrimaryReleaseDateLte { get; init; }

    /// <summary>Gets region.</summary>
    public string? Region { get; init; }

    /// <summary>Gets release date.gte.</summary>
    public DateOnly? ReleaseDateGte { get; init; }

    /// <summary>Gets release date.lte.</summary>
    public DateOnly? ReleaseDateLte { get; init; }

    /// <summary>Gets sort by Supported values: original_title.asc, original_title.desc, popularity.asc, popularity.desc, revenue.asc, revenue.desc, primary_release_date.asc, title.asc, title.desc, primary_release_date.desc, vote_average.asc, vote_average.desc, vote_count.asc, vote_count.desc.</summary>
    public string? SortBy { get; init; }

    /// <summary>Gets vote average.gte.</summary>
    public double? VoteAverageGte { get; init; }

    /// <summary>Gets vote average.lte.</summary>
    public double? VoteAverageLte { get; init; }

    /// <summary>Gets vote count.gte.</summary>
    public double? VoteCountGte { get; init; }

    /// <summary>Gets vote count.lte.</summary>
    public double? VoteCountLte { get; init; }

    /// <summary>Gets use in conjunction with `with_watch_monetization_types ` or `with_watch_providers `.</summary>
    public string? WatchRegion { get; init; }

    /// <summary>Gets can be a comma (`AND`) or pipe (`OR`) separated query.</summary>
    public string? WithCast { get; init; }

    /// <summary>Gets can be a comma (`AND`) or pipe (`OR`) separated query.</summary>
    public string? WithCompanies { get; init; }

    /// <summary>Gets can be a comma (`AND`) or pipe (`OR`) separated query.</summary>
    public string? WithCrew { get; init; }

    /// <summary>Gets can be a comma (`AND`) or pipe (`OR`) separated query.</summary>
    public string? WithGenres { get; init; }

    /// <summary>Gets can be a comma (`AND`) or pipe (`OR`) separated query.</summary>
    public string? WithKeywords { get; init; }

    /// <summary>Gets with origin country.</summary>
    public string? WithOriginCountry { get; init; }

    /// <summary>Gets with original language.</summary>
    public string? WithOriginalLanguage { get; init; }

    /// <summary>Gets can be a comma (`AND`) or pipe (`OR`) separated query.</summary>
    public string? WithPeople { get; init; }

    /// <summary>Gets possible values are: [1, 2, 3, 4, 5, 6] can be a comma (`AND`) or pipe (`OR`) separated query, can be used in conjunction with `region`.</summary>
    public string? WithReleaseType { get; init; }

    /// <summary>Gets with runtime.gte.</summary>
    public int? WithRuntimeGte { get; init; }

    /// <summary>Gets with runtime.lte.</summary>
    public int? WithRuntimeLte { get; init; }

    /// <summary>Gets possible values are: [flatrate, free, ads, rent, buy] use in conjunction with `watch_region`, can be a comma (`AND`) or pipe (`OR`) separated query.</summary>
    public string? WithWatchMonetizationTypes { get; init; }

    /// <summary>Gets use in conjunction with `watch_region`, can be a comma (`AND`) or pipe (`OR`) separated query.</summary>
    public string? WithWatchProviders { get; init; }

    /// <summary>Gets without companies.</summary>
    public string? WithoutCompanies { get; init; }

    /// <summary>Gets without genres.</summary>
    public string? WithoutGenres { get; init; }

    /// <summary>Gets without keywords.</summary>
    public string? WithoutKeywords { get; init; }

    /// <summary>Gets without watch providers.</summary>
    public string? WithoutWatchProviders { get; init; }

    /// <summary>Gets year.</summary>
    public int? Year { get; init; }

    /// <summary>Gets whether to use the configured language when Language is omitted. Set false to leave language to the server.</summary>
    public bool UseDefaultLanguage { get; init; } = true;

    internal IReadOnlyList<KeyValuePair<string, string>> ToParameters(string? defaultLanguage)
    {
        var result = new List<KeyValuePair<string, string>>();
        if (Certification is { } valueCertification)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueCertification, nameof(Certification));
            result.Add(new("certification", valueCertification));
        }

        if (CertificationGte is { } valueCertificationGte)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueCertificationGte, nameof(CertificationGte));
            result.Add(new("certification.gte", valueCertificationGte));
        }

        if (CertificationLte is { } valueCertificationLte)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueCertificationLte, nameof(CertificationLte));
            result.Add(new("certification.lte", valueCertificationLte));
        }

        if (CertificationCountry is { } valueCertificationCountry)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueCertificationCountry, nameof(CertificationCountry));
            result.Add(new("certification_country", valueCertificationCountry));
        }

        if (IncludeAdult is { } valueIncludeAdult)
        {
            result.Add(new("include_adult", valueIncludeAdult ? "true" : "false"));
        }

        if (IncludeVideo is { } valueIncludeVideo)
        {
            result.Add(new("include_video", valueIncludeVideo ? "true" : "false"));
        }

        if ((Language ?? (!UseDefaultLanguage || string.IsNullOrWhiteSpace(defaultLanguage) ? null : defaultLanguage)) is { } valueLanguage)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueLanguage, nameof(Language));
            result.Add(new("language", valueLanguage));
        }

        if (Page is { } valuePage)
        {
            TmdbRequestValidation.Page(valuePage, nameof(Page));
            result.Add(new("page", valuePage.ToString(CultureInfo.InvariantCulture)));
        }

        if (PrimaryReleaseYear is { } valuePrimaryReleaseYear)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(valuePrimaryReleaseYear, 1000, nameof(PrimaryReleaseYear));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(valuePrimaryReleaseYear, 9999, nameof(PrimaryReleaseYear));

            result.Add(new("primary_release_year", valuePrimaryReleaseYear.ToString(CultureInfo.InvariantCulture)));
        }

        if (PrimaryReleaseDateGte is { } valuePrimaryReleaseDateGte)
        {
            result.Add(new("primary_release_date.gte", valuePrimaryReleaseDateGte.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        if (PrimaryReleaseDateLte is { } valuePrimaryReleaseDateLte)
        {
            result.Add(new("primary_release_date.lte", valuePrimaryReleaseDateLte.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        if (Region is { } valueRegion)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueRegion, nameof(Region));
            result.Add(new("region", valueRegion));
        }

        if (ReleaseDateGte is { } valueReleaseDateGte)
        {
            result.Add(new("release_date.gte", valueReleaseDateGte.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        if (ReleaseDateLte is { } valueReleaseDateLte)
        {
            result.Add(new("release_date.lte", valueReleaseDateLte.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        if (SortBy is { } valueSortBy)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueSortBy, nameof(SortBy));
            TmdbRequestValidation.Choice(valueSortBy, nameof(SortBy), "original_title.asc", "original_title.desc", "popularity.asc", "popularity.desc", "revenue.asc", "revenue.desc", "primary_release_date.asc", "title.asc", "title.desc", "primary_release_date.desc", "vote_average.asc", "vote_average.desc", "vote_count.asc", "vote_count.desc");
            result.Add(new("sort_by", valueSortBy));
        }

        if (VoteAverageGte is { } valueVoteAverageGte)
        {
            TmdbRequestValidation.Finite(valueVoteAverageGte, nameof(VoteAverageGte));

            ArgumentOutOfRangeException.ThrowIfNegative(valueVoteAverageGte, nameof(VoteAverageGte));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(valueVoteAverageGte, 10, nameof(VoteAverageGte));

            result.Add(new("vote_average.gte", valueVoteAverageGte.ToString(CultureInfo.InvariantCulture)));
        }

        if (VoteAverageLte is { } valueVoteAverageLte)
        {
            TmdbRequestValidation.Finite(valueVoteAverageLte, nameof(VoteAverageLte));

            ArgumentOutOfRangeException.ThrowIfNegative(valueVoteAverageLte, nameof(VoteAverageLte));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(valueVoteAverageLte, 10, nameof(VoteAverageLte));

            result.Add(new("vote_average.lte", valueVoteAverageLte.ToString(CultureInfo.InvariantCulture)));
        }

        if (VoteCountGte is { } valueVoteCountGte)
        {
            TmdbRequestValidation.Finite(valueVoteCountGte, nameof(VoteCountGte));

            ArgumentOutOfRangeException.ThrowIfNegative(valueVoteCountGte, nameof(VoteCountGte));

            result.Add(new("vote_count.gte", valueVoteCountGte.ToString(CultureInfo.InvariantCulture)));
        }

        if (VoteCountLte is { } valueVoteCountLte)
        {
            TmdbRequestValidation.Finite(valueVoteCountLte, nameof(VoteCountLte));

            ArgumentOutOfRangeException.ThrowIfNegative(valueVoteCountLte, nameof(VoteCountLte));

            result.Add(new("vote_count.lte", valueVoteCountLte.ToString(CultureInfo.InvariantCulture)));
        }

        if (WatchRegion is { } valueWatchRegion)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWatchRegion, nameof(WatchRegion));
            result.Add(new("watch_region", valueWatchRegion));
        }

        if (WithCast is { } valueWithCast)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithCast, nameof(WithCast));
            result.Add(new("with_cast", valueWithCast));
        }

        if (WithCompanies is { } valueWithCompanies)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithCompanies, nameof(WithCompanies));
            result.Add(new("with_companies", valueWithCompanies));
        }

        if (WithCrew is { } valueWithCrew)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithCrew, nameof(WithCrew));
            result.Add(new("with_crew", valueWithCrew));
        }

        if (WithGenres is { } valueWithGenres)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithGenres, nameof(WithGenres));
            result.Add(new("with_genres", valueWithGenres));
        }

        if (WithKeywords is { } valueWithKeywords)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithKeywords, nameof(WithKeywords));
            result.Add(new("with_keywords", valueWithKeywords));
        }

        if (WithOriginCountry is { } valueWithOriginCountry)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithOriginCountry, nameof(WithOriginCountry));
            result.Add(new("with_origin_country", valueWithOriginCountry));
        }

        if (WithOriginalLanguage is { } valueWithOriginalLanguage)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithOriginalLanguage, nameof(WithOriginalLanguage));
            result.Add(new("with_original_language", valueWithOriginalLanguage));
        }

        if (WithPeople is { } valueWithPeople)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithPeople, nameof(WithPeople));
            result.Add(new("with_people", valueWithPeople));
        }

        if (WithReleaseType is { } valueWithReleaseType)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithReleaseType, nameof(WithReleaseType));
            result.Add(new("with_release_type", valueWithReleaseType));
        }

        if (WithRuntimeGte is { } valueWithRuntimeGte)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(valueWithRuntimeGte, nameof(WithRuntimeGte));

            result.Add(new("with_runtime.gte", valueWithRuntimeGte.ToString(CultureInfo.InvariantCulture)));
        }

        if (WithRuntimeLte is { } valueWithRuntimeLte)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(valueWithRuntimeLte, nameof(WithRuntimeLte));

            result.Add(new("with_runtime.lte", valueWithRuntimeLte.ToString(CultureInfo.InvariantCulture)));
        }

        if (WithWatchMonetizationTypes is { } valueWithWatchMonetizationTypes)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithWatchMonetizationTypes, nameof(WithWatchMonetizationTypes));
            result.Add(new("with_watch_monetization_types", valueWithWatchMonetizationTypes));
        }

        if (WithWatchProviders is { } valueWithWatchProviders)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithWatchProviders, nameof(WithWatchProviders));
            result.Add(new("with_watch_providers", valueWithWatchProviders));
        }

        if (WithoutCompanies is { } valueWithoutCompanies)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithoutCompanies, nameof(WithoutCompanies));
            result.Add(new("without_companies", valueWithoutCompanies));
        }

        if (WithoutGenres is { } valueWithoutGenres)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithoutGenres, nameof(WithoutGenres));
            result.Add(new("without_genres", valueWithoutGenres));
        }

        if (WithoutKeywords is { } valueWithoutKeywords)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithoutKeywords, nameof(WithoutKeywords));
            result.Add(new("without_keywords", valueWithoutKeywords));
        }

        if (WithoutWatchProviders is { } valueWithoutWatchProviders)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithoutWatchProviders, nameof(WithoutWatchProviders));
            result.Add(new("without_watch_providers", valueWithoutWatchProviders));
        }

        if (Year is { } valueYear)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(valueYear, 1000, nameof(Year));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(valueYear, 9999, nameof(Year));

            result.Add(new("year", valueYear.ToString(CultureInfo.InvariantCulture)));
        }

        return result;
    }
}
