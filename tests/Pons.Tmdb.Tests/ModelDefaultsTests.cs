using System.Text.Json;
using Pons.Tmdb.Serialization;

namespace Pons.Tmdb.Tests;

public sealed class ModelDefaultsTests
{
    [Fact]
    public void MissingFields_HaveTheirDefaults()
    {
        var movie = JsonSerializer.Deserialize("""{"id":1}""", TmdbJsonContext.Default.TmdbMovie)!;
        var page = JsonSerializer.Deserialize("{}", TmdbJsonContext.Default.TmdbPageTmdbMovieResult)!;
        var configuration = JsonSerializer.Deserialize("{}", TmdbJsonContext.Default.TmdbConfiguration)!;
        var titles = JsonSerializer.Deserialize("{}", TmdbJsonContext.Default.TmdbAlternativeTitles)!;

        (movie.Title, movie.Genres.Count).ShouldBe(("", 0));
        page.Results.ShouldBeEmpty();
        configuration.Images.PosterSizes.ShouldBeEmpty();
        titles.Titles.ShouldBeEmpty();
    }
}
