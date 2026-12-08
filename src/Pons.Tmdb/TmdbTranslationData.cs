namespace Pons.Tmdb;

/// <summary>The translated texts of a movie or series.</summary>
public sealed record TmdbTranslationData
{
    /// <summary>Gets the translated title of a movie; empty when not translated.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the translated name of a series; empty when not translated.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the translated synopsis.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the translated tagline.</summary>
    public string? Tagline { get; init; }

    /// <summary>Gets the home page for that language.</summary>
    public string? Homepage { get; init; }
}
