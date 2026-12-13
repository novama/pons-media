using Pons.Testing;

namespace Pons.OpenSubtitles.Tests;

public sealed class AboutTests
{
    [Fact]
    public void LocalAbout_MatchesCanonicalMetadataAndGeneratedDocumentation()
    {
        var about = OpenSubtitlesClientInfo.About;
        about.ShouldBeSameAs(OpenSubtitlesClientInfo.About);
        ApiClientAboutAssertions.Verify(about, typeof(OpenSubtitlesClientInfo).Assembly, "opensubtitles");
    }
}
