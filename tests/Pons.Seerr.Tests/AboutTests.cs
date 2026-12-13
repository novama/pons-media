using Pons.Testing;

namespace Pons.Seerr.Tests;

public sealed class AboutTests
{
    [Fact]
    public void LocalAbout_MatchesCanonicalMetadataAndGeneratedDocumentation()
    {
        var about = SeerrClientInfo.About;
        about.ShouldBeSameAs(SeerrClientInfo.About);
        ApiClientAboutAssertions.Verify(about, typeof(SeerrClientInfo).Assembly, "seerr");
    }
}
