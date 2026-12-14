using Pons.Testing;

namespace Pons.Bazarr.Tests;

public sealed class AboutTests
{
    [Fact]
    public void LocalAbout_MatchesCanonicalMetadataAndGeneratedDocumentation()
    {
        var about = BazarrClientInfo.About;
        about.ShouldBeSameAs(BazarrClientInfo.About);
        ApiClientAboutAssertions.Verify(about, typeof(BazarrClientInfo).Assembly, "bazarr");
    }
}
