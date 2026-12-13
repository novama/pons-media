using Pons.Testing;

namespace Pons.Tmdb.Tests;

public sealed class AboutTests
{
    [Fact]
    public void LocalAbout_MatchesCanonicalMetadataAndGeneratedDocumentation()
    {
        var about = TmdbClientInfo.About;
        about.ShouldBeSameAs(TmdbClientInfo.About);
        ApiClientAboutAssertions.Verify(about, typeof(TmdbClientInfo).Assembly, "tmdb");
    }
}
