using System.Text.Json;
using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles.Tests;

public sealed class ModelDefaultsTests
{
    [Fact]
    public void MissingLists_AreEmptyNotNull()
    {
        var guess = JsonSerializer.Deserialize("{}", OpenSubtitlesJsonContext.Default.FileNameGuess)!;
        var page = JsonSerializer.Deserialize("{}", OpenSubtitlesJsonContext.Default.SubtitlePage)!;
        var subtitle = JsonSerializer.Deserialize("""{"id":"1","attributes":{}}""",
            OpenSubtitlesJsonContext.Default.SubtitlePage);

        guess.Other.ShouldBeEmpty();
        page.Data.ShouldBeEmpty();
        subtitle!.Data.ShouldBeEmpty();
    }

    [Fact]
    public void MissingObjectsAndStrings_HaveTheirDefaults()
    {
        var feature = JsonSerializer.Deserialize("""{"data":[{"id":"1"}]}""",
            OpenSubtitlesJsonContext.Default.DataEnvelopeIReadOnlyListFeature)!.Data!.ShouldHaveSingleItem();

        feature.Attributes.TitleAka.ShouldBeEmpty();
        feature.Attributes.SubtitlesCounts.ShouldBeEmpty();
        feature.Attributes.Seasons.ShouldBeEmpty();
    }
}
