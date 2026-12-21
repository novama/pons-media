using Pons.Testing;

namespace Pons.Omdb.Tests;

public sealed class AboutTests
{
    [Fact]
    public void LocalAbout_MatchesCanonicalMetadataAndGeneratedDocumentation()
    {
        var about = OmdbClientInfo.About;
        about.ShouldBeSameAs(OmdbClientInfo.About);
        ApiClientAboutAssertions.Verify(about, typeof(OmdbClientInfo).Assembly, "omdb");
    }
}
