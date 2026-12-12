using System.Globalization;
using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

/// <summary>Query parameters for TMDB v3 requests.</summary>
/// <remarks>Values apply only to this catalog request.</remarks>
public sealed record TmdbDiscoverTvQuery
{
    /// <summary>Gets air date.gte.</summary>
    public DateOnly? AirDateGte { get; init; }

    /// <summary>Gets air date.lte.</summary>
    public DateOnly? AirDateLte { get; init; }

    /// <summary>Gets first air date year.</summary>
    public int? FirstAirDateYear { get; init; }

    /// <summary>Gets first air date.gte.</summary>
    public DateOnly? FirstAirDateGte { get; init; }

    /// <summary>Gets first air date.lte.</summary>
    public DateOnly? FirstAirDateLte { get; init; }

    /// <summary>Gets include adult.</summary>
    public bool? IncludeAdult { get; init; }

    /// <summary>Gets include null first air dates.</summary>
    public bool? IncludeNullFirstAirDates { get; init; }

    /// <summary>Gets language.</summary>
    public string? Language { get; init; }

    /// <summary>Gets page.</summary>
    public int? Page { get; init; }

    /// <summary>Gets screened theatrically.</summary>
    public bool? ScreenedTheatrically { get; init; }

    /// <summary>Gets sort by Supported values: first_air_date.asc, first_air_date.desc, name.asc, name.desc, original_name.asc, original_name.desc, popularity.asc, popularity.desc, vote_average.asc, vote_average.desc, vote_count.asc, vote_count.desc.</summary>
    public string? SortBy { get; init; }

    /// <summary>Gets timezone.</summary>
    public string? Timezone { get; init; }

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
    public string? WithCompanies { get; init; }

    /// <summary>Gets can be a comma (`AND`) or pipe (`OR`) separated query.</summary>
    public string? WithGenres { get; init; }

    /// <summary>Gets can be a comma (`AND`) or pipe (`OR`) separated query.</summary>
    public string? WithKeywords { get; init; }

    /// <summary>Gets with networks.</summary>
    public int? WithNetworks { get; init; }

    /// <summary>Gets with origin country.</summary>
    public string? WithOriginCountry { get; init; }

    /// <summary>Gets with original language.</summary>
    public string? WithOriginalLanguage { get; init; }

    /// <summary>Gets with runtime.gte.</summary>
    public int? WithRuntimeGte { get; init; }

    /// <summary>Gets with runtime.lte.</summary>
    public int? WithRuntimeLte { get; init; }

    /// <summary>Gets possible values are: [0, 1, 2, 3, 4, 5], can be a comma (`AND`) or pipe (`OR`) separated query.</summary>
    public string? WithStatus { get; init; }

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

    /// <summary>Gets possible values are: [0, 1, 2, 3, 4, 5, 6], can be a comma (`AND`) or pipe (`OR`) separated query.</summary>
    public string? WithType { get; init; }

    /// <summary>Gets whether to use the configured language when Language is omitted. Set false to leave language to the server.</summary>
    public bool UseDefaultLanguage { get; init; } = true;

    internal IReadOnlyList<KeyValuePair<string, string>> ToParameters(string? defaultLanguage)
    {
        var result = new List<KeyValuePair<string, string>>();
        if (AirDateGte is { } valueAirDateGte)
        {
            result.Add(new("air_date.gte", valueAirDateGte.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        if (AirDateLte is { } valueAirDateLte)
        {
            result.Add(new("air_date.lte", valueAirDateLte.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        if (FirstAirDateYear is { } valueFirstAirDateYear)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(valueFirstAirDateYear, 1000, nameof(FirstAirDateYear));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(valueFirstAirDateYear, 9999, nameof(FirstAirDateYear));

            result.Add(new("first_air_date_year", valueFirstAirDateYear.ToString(CultureInfo.InvariantCulture)));
        }

        if (FirstAirDateGte is { } valueFirstAirDateGte)
        {
            result.Add(new("first_air_date.gte", valueFirstAirDateGte.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        if (FirstAirDateLte is { } valueFirstAirDateLte)
        {
            result.Add(new("first_air_date.lte", valueFirstAirDateLte.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        if (IncludeAdult is { } valueIncludeAdult)
        {
            result.Add(new("include_adult", valueIncludeAdult ? "true" : "false"));
        }

        if (IncludeNullFirstAirDates is { } valueIncludeNullFirstAirDates)
        {
            result.Add(new("include_null_first_air_dates", valueIncludeNullFirstAirDates ? "true" : "false"));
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

        if (ScreenedTheatrically is { } valueScreenedTheatrically)
        {
            result.Add(new("screened_theatrically", valueScreenedTheatrically ? "true" : "false"));
        }

        if (SortBy is { } valueSortBy)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueSortBy, nameof(SortBy));
            TmdbRequestValidation.Choice(valueSortBy, nameof(SortBy), "first_air_date.asc", "first_air_date.desc", "name.asc", "name.desc", "original_name.asc", "original_name.desc", "popularity.asc", "popularity.desc", "vote_average.asc", "vote_average.desc", "vote_count.asc", "vote_count.desc");
            result.Add(new("sort_by", valueSortBy));
        }

        if (Timezone is { } valueTimezone)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueTimezone, nameof(Timezone));
            result.Add(new("timezone", valueTimezone));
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

        if (WithCompanies is { } valueWithCompanies)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithCompanies, nameof(WithCompanies));
            result.Add(new("with_companies", valueWithCompanies));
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

        if (WithNetworks is { } valueWithNetworks)
        {
            result.Add(new("with_networks", valueWithNetworks.ToString(CultureInfo.InvariantCulture)));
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

        if (WithStatus is { } valueWithStatus)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithStatus, nameof(WithStatus));
            result.Add(new("with_status", valueWithStatus));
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

        if (WithType is { } valueWithType)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWithType, nameof(WithType));
            result.Add(new("with_type", valueWithType));
        }

        return result;
    }
}
