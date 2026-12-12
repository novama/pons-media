using System.Globalization;
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Pons.Sonarr.Tests;

public sealed class CatalogReadTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("calendar", "calendar")]
    [InlineData("diskSpace", "diskspace")]
    [InlineData("customFormats", "customformat")]
    [InlineData("qualityDefinitions", "qualitydefinition")]
    [InlineData("qualityProfiles", "qualityprofile")]
    public async Task ReadOperations_UseAuthenticatedGetAndDeserializeTypedData(string operation, string route)
    {
        using var fixture = JsonDocument.Parse(await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Responses", "CatalogReads.json"), Token));
        using var handler = new Handler(fixture.RootElement.GetProperty(operation).GetRawText());
        using var http = new HttpClient(handler);
        ISonarrClient client = Create(http);

        switch (operation)
        {
            case "calendar":
                {
                    var item = (await client.GetCalendarAsync(cancellationToken: Token)).Single();
                    item.Id.ShouldBe(7);
                    item.Series!.Title.ShouldBe("Example series");
                    item.EpisodeFile!.Size.ShouldBe(9000000000);
                    item.Images.Single().CoverType.ShouldBe("screenshot");
                    break;
                }
            case "diskSpace":
                {
                    var item = (await client.GetDiskSpaceAsync(Token)).Single();
                    item.FreeSpace.ShouldBe(9000000000);
                    item.TotalSpace.ShouldBe(12000000000);
                    item.Path.ShouldBe("/media");
                    break;
                }
            case "customFormats":
                {
                    var item = (await client.GetCustomFormatsAsync(Token)).Single();
                    item.IncludeCustomFormatWhenRenaming.ShouldBeTrue();
                    item.AdditionalData["futureFormat"].GetString().ShouldBe("kept");
                    var spec = item.Specifications.Single();
                    spec.Implementation.ShouldBe("ReleaseTitleSpecification");
                    spec.Required.ShouldBeTrue();
                    spec.AdditionalData["futureSpec"].GetProperty("added").GetBoolean().ShouldBeTrue();
                    spec.Fields[0].Value!.Value.GetString().ShouldBe("HDR|DV");
                    spec.Fields[1].Value!.Value.GetInt32().ShouldBe(2160);
                    spec.Fields[2].Value!.Value.GetBoolean().ShouldBeTrue();
                    spec.Fields[3].Value!.Value.GetArrayLength().ShouldBe(2);
                    spec.Fields[4].Value!.Value.GetProperty("mode").GetString().ShouldBe("exact");
                    spec.Fields[5].Value.ShouldBeNull();
                    break;
                }
            case "qualityDefinitions":
                {
                    var item = (await client.GetQualityDefinitionsAsync(Token)).Single();
                    item.Quality!.Resolution.ShouldBe(1080);
                    item.MinSize.ShouldBe(1.5);
                    item.MaxSize.ShouldBeNull();
                    item.PreferredSize.ShouldBe(2.25);
                    break;
                }
            default:
                {
                    var profile = (await client.GetQualityProfilesAsync(Token)).Single();
                    profile.MinUpgradeFormatScore.ShouldBe(50);
                    profile.FormatItems[0].Format.ShouldBe(5);
                    profile.FormatItems[0].Score.ShouldBe(100);
                    profile.FormatItems[1].Score.ShouldBe(-10000);
                    profile.Items.ShouldBeEmpty();

                    break;
                }
        }

        handler.Path.ShouldBe("/proxy/api/v3/" + route);
        handler.Disposed.ShouldBeTrue();
        handler.Calls.ShouldBe(1);
    }

    [Fact]
    public async Task CalendarFilters_PreserveDatesTagsAndInclusionFlagsAcrossCultures()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        var client = Create(http);
        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            await client.GetCalendarAsync(new SonarrCalendarQuery
            {
                Start = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero),
                End = new DateTimeOffset(2026, 12, 2, 0, 0, 0, TimeSpan.Zero),
                IncludeUnmonitored = false,
                Tags = ["4K & HDR", "7"],
                IncludeSeries = true,
                IncludeEpisodeFile = true,
                IncludeEpisodeImages = true,
            }, Token);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }

        handler.Path.ShouldBe("/proxy/api/v3/calendar?start=2026-12-01T00%3A00%3A00.0000000%2B00%3A00" +
            "&end=2026-12-02T00%3A00%3A00.0000000%2B00%3A00&unmonitored=false&includeSeries=true&includeEpisodeFile=true&includeEpisodeImages=true&tags=4K%20%26%20HDR%2C7");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("one,two")]
    [InlineData(null)]
    public void InvalidCalendarTag_IsRejectedBeforeSending(string? tag)
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);

        Should.Throw<ArgumentException>(() => Create(http).GetCalendarAsync(new SonarrCalendarQuery { Tags = [tag!] }, Token));

        handler.Calls.ShouldBe(0);
    }

    [Fact]
    public void ReversedCalendarRange_IsRejectedBeforeSending()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);

        Should.Throw<ArgumentException>(() => Create(http).GetCalendarAsync(new SonarrCalendarQuery
        {
            Start = new DateTimeOffset(2026, 12, 2, 0, 0, 0, TimeSpan.Zero),
            End = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero),
        }, Token));

        handler.Calls.ShouldBe(0);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"formatItems\":null}")]
    public async Task ProfileFormatItems_MissingOrNull_AreEmpty(string item)
    {
        using var handler = new Handler("[" + item + "]");
        using var http = new HttpClient(handler);

        var profile = (await Create(http).GetQualityProfilesAsync(Token)).Single();

        profile.FormatItems.ShouldBeEmpty();
    }

    [Fact]
    public async Task MissingSpecificationCollections_AreEmpty()
    {
        using var handler = new Handler("""[{"specifications":null},{"specifications":[{"fields":null}]}]""");
        using var http = new HttpClient(handler);

        var formats = await Create(http).GetCustomFormatsAsync(Token);

        formats[0].Specifications.ShouldBeEmpty();
        formats[1].Specifications.Single().Fields.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task FailedListRead_ThrowsWithStatusAndDisposesContent(HttpStatusCode status)
    {
        using var handler = new Handler("{\"message\":\"private-body\"}", status);
        using var http = new HttpClient(handler);

        var error = await Should.ThrowAsync<SonarrException>(() => Create(http).GetCustomFormatsAsync(Token));

        error.StatusCode.ShouldBe(status);
        error.Message.ShouldNotContain("private-body");
        handler.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("not JSON")]
    public async Task InvalidArrayRead_Throws(string body)
    {
        using var handler = new Handler(body);
        using var http = new HttpClient(handler);

        await Should.ThrowAsync<SonarrException>(() => Create(http).GetDiskSpaceAsync(Token));

        handler.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task EmptyCatalogLists_AreAccepted()
    {
        using var handler = new Handler("[]");
        using var http = new HttpClient(handler);
        var client = Create(http);

        (await client.GetCalendarAsync(cancellationToken: Token)).ShouldBeEmpty();
        (await client.GetDiskSpaceAsync(Token)).ShouldBeEmpty();
        (await client.GetCustomFormatsAsync(Token)).ShouldBeEmpty();
        (await client.GetQualityDefinitionsAsync(Token)).ShouldBeEmpty();
    }

    private static SonarrClient Create(HttpClient http) => new(http, Options.Create(new SonarrOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "example-key",
    }));

    private sealed class Handler(string body, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
    {
        internal string? Path { get; private set; }
        internal int Calls { get; private set; }
        internal bool Disposed { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            request.Method.ShouldBe(HttpMethod.Get);
            request.Content.ShouldBeNull();
            request.Headers.GetValues("X-Api-Key").Single().ShouldBe("example-key");
            request.Headers.Accept.Single().MediaType.ShouldBe("application/json");
            Calls++;
            Path = request.RequestUri!.PathAndQuery;
            return Task.FromResult(new HttpResponseMessage(status) { Content = new TrackedContent(body, () => Disposed = true) });
        }
    }

    private sealed class TrackedContent(string body, Action onDispose) : StringContent(body)
    {
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                onDispose();
            }
            base.Dispose(disposing);
        }
    }
}
