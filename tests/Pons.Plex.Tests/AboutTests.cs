using Pons.Testing;

namespace Pons.Plex.Tests;

public sealed class AboutTests
{
    [Fact]
    public void LocalAbout_MatchesCanonicalMetadataAndGeneratedDocumentation()
    {
        var about = PlexClientInfo.About;
        about.ShouldBeSameAs(PlexClientInfo.About);
        ApiClientAboutAssertions.Verify(about, typeof(PlexClientInfo).Assembly, "plex");
    }
}
