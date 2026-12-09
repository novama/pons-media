namespace Pons.OpenSubtitles.Tests;

public sealed class SubtitleSearchTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Page_BelowOne_IsRefused(int page)
    {
        var search = new SubtitleSearch { Languages = ["en"], TmdbId = 1, Page = page };

        Should.Throw<ArgumentOutOfRangeException>(() => search.ToQueryString()).ParamName.ShouldBe("Page");
    }

    [Fact]
    public void Episode_ParametersSortedAndDefaultsLeftOut()
    {
        var search = new SubtitleSearch
        {
            Languages = ["pt-BR", "es", "es"],
            ParentTmdbId = 1396,
            SeasonNumber = 5,
            EpisodeNumber = 14,
            MovieHash = "8E245D9679D31E12",
        };

        search.ToQueryString().ShouldBe(
            "episode_number=14&languages=es,pt-br&moviehash=8e245d9679d31e12&parent_tmdb_id=1396&season_number=5");
    }

    [Fact]
    public void Filters_OnlyWhenTheyDifferFromTheApiDefaults()
    {
        var search = new SubtitleSearch
        {
            Languages = ["en"],
            Query = "The Thing",
            Year = 1982,
            HearingImpaired = SubtitleFilter.Exclude,
            ForeignPartsOnly = SubtitleFilter.Exclude,
            MachineTranslated = true,
            AiTranslated = false,
            TrustedSourcesOnly = true,
            Page = 2,
        };

        search.ToQueryString().ShouldBe(
            "ai_translated=exclude&foreign_parts_only=exclude&hearing_impaired=exclude&languages=en" +
            "&machine_translated=include&page=2&query=the%20thing&trusted_sources=only&year=1982");
    }

    [Fact]
    public void NoLanguage_IsRefused() =>
        Should.Throw<ArgumentException>(() => new SubtitleSearch { Languages = [], TmdbId = 1 }.ToQueryString());

    [Fact]
    public void NothingToSearchBy_IsRefused() =>
        Should.Throw<ArgumentException>(() => new SubtitleSearch { Languages = ["en"] }.ToQueryString());
}
