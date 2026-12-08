namespace Pons.Tmdb;

/// <summary>The translations of a movie or series.</summary>
public sealed record TmdbTranslations
{
    private readonly IReadOnlyList<TmdbTranslation>? _translations;

    /// <summary>Gets the translations.</summary>
    public IReadOnlyList<TmdbTranslation> Translations
    {
        get => _translations ?? [];
        init => _translations = value;
    }
}
