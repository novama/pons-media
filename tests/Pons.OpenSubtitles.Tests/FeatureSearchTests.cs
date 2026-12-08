namespace Pons.OpenSubtitles.Tests;

public sealed class FeatureSearchTests
{
    [Fact]
    public void QueryString_IsSortedAndLowerCase() =>
        new FeatureSearch { Query = "Breaking Bad", Type = "TVShow", Year = 2008, TmdbId = 1396 }.ToQueryString()
            .ShouldBe("query=breaking%20bad&tmdb_id=1396&type=tvshow&year=2008");

    [Fact]
    public void QueryString_ById() =>
        new FeatureSearch { ImdbId = 903747 }.ToQueryString().ShouldBe("imdb_id=903747");
}
