using Pons.Testing;

namespace Pons.Radarr.Tests;

public sealed class AboutTests
{
    [Fact]
    public void LocalAbout_MatchesCanonicalMetadataAndGeneratedDocumentation()
    {
        var about = RadarrClientInfo.About;
        about.ShouldBeSameAs(RadarrClientInfo.About);
        ApiClientAboutAssertions.Verify(about, typeof(RadarrClientInfo).Assembly, "radarr");
    }
}
