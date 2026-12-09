namespace Pons.Plex.Tests;

public sealed class PlexLibrarySectionTests
{
    [Theory]
    [InlineData("/", "/movies/a.mkv", true)]
    [InlineData("/", "/", true)]
    [InlineData("/", "relative/a.mkv", false)]
    [InlineData("C:\\", "C:\\Movies\\a.mkv", true)]
    [InlineData("C:\\", "D:\\Movies\\a.mkv", false)]
    [InlineData("/data/movies/", "/data/movies", true)]
    [InlineData("/data/movies", "/data/moviesOld/a.mkv", false)]
    [InlineData("", "/movies/a.mkv", false)]
    public void Contains_FolderBoundaries_AreRespected(string folder, string path, bool expected)
    {
        var section = new PlexLibrarySection { Locations = [new PlexLocation { Path = folder }] };

        section.Contains(path).ShouldBe(expected);
    }

    [Fact]
    public void Contains_OrdinalComparison_RespectsServerCase()
    {
        var section = new PlexLibrarySection { Locations = [new PlexLocation { Path = "/data/Movies" }] };

        section.Contains("/data/movies/a.mkv").ShouldBeTrue();
        section.Contains("/data/movies/a.mkv", caseSensitive: true).ShouldBeFalse();
        section.Contains("/data/Movies/a.mkv", caseSensitive: true).ShouldBeTrue();
    }
}
