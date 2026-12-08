namespace Pons.OpenSubtitles;

/// <summary>A language subtitles can be in, from <c>GET /infos/languages</c>.</summary>
public sealed record SubtitleLanguage
{
    private readonly string? _languageCode;
    private readonly string? _languageName;

    /// <summary>Gets the code to search with, such as <c>en</c>, <c>pt-br</c> or <c>ea</c> (Spanish, Latin America).</summary>
    public string LanguageCode
    {
        get => _languageCode ?? "";
        init => _languageCode = value;
    }

    /// <summary>Gets the name in English.</summary>
    public string LanguageName
    {
        get => _languageName ?? "";
        init => _languageName = value;
    }
}
