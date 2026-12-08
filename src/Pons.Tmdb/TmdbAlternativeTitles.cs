using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>The other titles of a movie or series.</summary>
public sealed record TmdbAlternativeTitles
{
    private readonly IReadOnlyList<TmdbAlternativeTitle>? _titles;

    /// <summary>Gets the titles.</summary>
    public IReadOnlyList<TmdbAlternativeTitle> Titles
    {
        get => _titles ?? [];
        init => _titles = value;
    }

    // Series list their titles under "results"; movies under "titles".
    [JsonInclude]
    [JsonPropertyName("results")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    internal IReadOnlyList<TmdbAlternativeTitle>? Results
    {
        get => null;
        init
        {
            if (value is not null)
            {
                Titles = value;
            }
        }
    }
}
