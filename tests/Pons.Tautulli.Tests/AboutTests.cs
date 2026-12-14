using Pons.Testing;

namespace Pons.Tautulli.Tests;

public sealed class AboutTests
{
    [Fact]
    public void LocalAbout_MatchesCanonicalMetadataAndGeneratedDocumentation()
    {
        var about = TautulliClientInfo.About;
        about.ShouldBeSameAs(TautulliClientInfo.About);
        ApiClientAboutAssertions.Verify(about, typeof(TautulliClientInfo).Assembly, "tautulli");
    }
}
