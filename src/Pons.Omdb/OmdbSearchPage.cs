namespace Pons.Omdb;

/// <summary>One materialized search page with the provider's total candidate count.</summary>
public sealed record OmdbSearchPage
{
    /// <summary>Gets the requested page number.</summary>
    public int Page { get; init; }

    /// <summary>Gets the reported total; the API exposes only pages 1 through 100.</summary>
    public int TotalResults { get; init; }

    /// <summary>Gets the candidates on this page; no candidate is selected automatically.</summary>
    public IReadOnlyList<OmdbSearchResult> Results { get => field ?? []; init; } = [];
}
