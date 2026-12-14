using Pons.Testing;

namespace Pons.Sonarr.Tests;

public sealed class AboutTests
{
    [Fact]
    public void LocalAbout_MatchesCanonicalMetadataAndGeneratedDocumentation()
    {
        var about = SonarrClientInfo.About;
        about.ShouldBeSameAs(SonarrClientInfo.About);
        ApiClientAboutAssertions.Verify(about, typeof(SonarrClientInfo).Assembly, "sonarr");
    }
}
