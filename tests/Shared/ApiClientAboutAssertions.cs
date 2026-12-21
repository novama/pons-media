using System.Globalization;
using System.Reflection;
using System.Text.Json;
using Pons.Http;

namespace Pons.Testing;

internal static class ApiClientAboutAssertions
{
    internal static void Verify(ApiClientAbout about, Assembly assembly, string slug)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "AboutMetadata", "api-clients.json")));
        var clients = document.RootElement.GetProperty("clients").EnumerateArray().ToArray();
        clients.ShouldNotBeEmpty();
        clients.Select(c => Text(c, "slug")).Distinct(StringComparer.Ordinal).Count().ShouldBe(clients.Length);
        var source = clients.Single(c => Text(c, "slug") == slug);
        about.ProviderName.ShouldBe(Text(source, "providerName"));
        about.PackageId.ShouldBe("Pons." + Text(source, "packageSuffix"));
        about.PackageId.ShouldBe(assembly.GetName().Name);
        about.PackageVersion.ShouldBe(assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!
            .InformationalVersion.Split('+')[0]);
        about.PackageVersion.ShouldNotBeNullOrWhiteSpace();
        about.ApiVersion.ShouldBe(Text(source, "apiVersion"));
        about.ApiBasePath.ShouldBe(Text(source, "apiBasePath"));
        about.DocumentationVersion.ShouldBe(Text(source, "documentationVersion"));
        about.PinnedProviderRelease.ShouldBe(Text(source, "pinnedProviderRelease"));
        about.LastReferenceReview.ShouldBe(DateOnly.ParseExact(Text(source, "lastReferenceReview")!,
            "yyyy-MM-dd", CultureInfo.InvariantCulture));
        about.CoverageSummary.ShouldBe(Text(source, "coverageSummary"));
        about.Capabilities.ShouldBe(source.GetProperty("capabilities").EnumerateArray().Select(c => c.GetString()!));
        about.Capabilities.ShouldNotBeEmpty();
        about.Capabilities.Distinct(StringComparer.Ordinal).Count().ShouldBe(about.Capabilities.Count);
        about.OfficialReferences.Select(r => r.Title).ShouldBe(source.GetProperty("officialReferences")
            .EnumerateArray().Select(r => Text(r, "title")));
        about.OfficialReferences.Select(r => r.Address.AbsoluteUri).ShouldBe(source.GetProperty("officialReferences")
            .EnumerateArray().Select(r => Text(r, "address")));
        about.OfficialReferences.ShouldNotBeEmpty();
        about.OfficialReferences.All(r => r.Address.Scheme == Uri.UriSchemeHttps).ShouldBeTrue();
        about.ApiNotes.AbsoluteUri.ShouldBe($"https://github.com/novama/pons-media/blob/main/docs/{slug}-api.md");
        Should.Throw<NotSupportedException>(() => ((IList<string>)about.Capabilities)[0] = "modified");
        Should.Throw<NotSupportedException>(() => ((IList<ApiReference>)about.OfficialReferences).Clear());

        var doc = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "AboutMetadata", "docs", slug + "-api.md"))
            .ReplaceLineEndings("\n");
        var rows = new List<string>
        {
            Text(source, "coverageSummary")!.Replace(about.PackageId, "`" + about.PackageId + "`", StringComparison.Ordinal),
            "", "| Item | Value |", "| --- | --- |", "| API | " + Text(source, "apiVersion") + " |",
        };
        if (Text(source, "apiBasePath") is { } basePath)
        {
            rows.Add("| Base path | `" + basePath + "` |");
        }
        if (Text(source, "documentationVersion") is { } documentation)
        {
            rows.Add("| Documentation | " + documentation + " |");
        }
        if (Text(source, "pinnedProviderRelease") is { } release)
        {
            rows.Add("| Pinned release | " + release + " |");
        }
        rows.Add("| Last checked | " + Text(source, "lastReferenceReview") + " |");
        rows.Add("| Capability groups | " + string.Join(", ", source.GetProperty("capabilities").EnumerateArray()
            .Select(c => "`" + c.GetString() + "`")) + " |");
        Block(doc, "API METADATA").ShouldBe(string.Join('\n', rows));
        Block(doc, "API REFERENCES").ShouldBe(string.Join('\n', source.GetProperty("officialReferences")
            .EnumerateArray().Select(r => "- [" + Text(r, "title") + "](" + Text(r, "address") + ")")));
    }

    private static string? Text(JsonElement source, string name) => source.GetProperty(name).GetString();

    private static string Block(string doc, string name)
    {
        var begin = $"<!-- BEGIN GENERATED {name} -->\n";
        var end = $"\n<!-- END GENERATED {name} -->";
        doc.Split(begin, StringSplitOptions.None).Length.ShouldBe(2);
        doc.Split(end, StringSplitOptions.None).Length.ShouldBe(2);
        return doc.Split(begin, StringSplitOptions.None)[1].Split(end, StringSplitOptions.None)[0];
    }
}
