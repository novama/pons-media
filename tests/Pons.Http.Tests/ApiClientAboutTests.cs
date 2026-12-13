namespace Pons.Http.Tests;

public sealed class ApiClientAboutTests
{
    [Fact]
    public void Collections_AreCopiedAndCannotMutateSharedMetadata()
    {
        string[] capabilities = ["catalog.read"];
        ApiReference[] references = [new() { Title = "Reference", Address = new Uri("https://example.test/docs") }];
        var about = new ApiClientAbout
        {
            ProviderName = "Example",
            PackageId = "Pons.Example",
            PackageVersion = "1.0.0",
            ApiVersion = "v1",
            LastReferenceReview = new DateOnly(2026, 12, 12),
            CoverageSummary = "Catalog reads.",
            Capabilities = capabilities,
            OfficialReferences = references,
            ApiNotes = new Uri("https://example.test/notes"),
        };
        capabilities[0] = "changed";
        references[0] = references[0] with { Title = "Changed" };

        about.Capabilities.ShouldBe(["catalog.read"]);
        about.OfficialReferences[0].Title.ShouldBe("Reference");
        Should.Throw<NotSupportedException>(() => ((IList<string>)about.Capabilities).Add("changed"));
        Should.Throw<NotSupportedException>(() => ((IList<ApiReference>)about.OfficialReferences).Clear());
        var copy = about with { Capabilities = ["status.read"] };
        copy.Capabilities.ShouldBe(["status.read"]);
        about.Capabilities.ShouldBe(["catalog.read"]);
        about.DocumentationVersion.ShouldBeNull();
        about.PinnedProviderRelease.ShouldBeNull();
        about.ApiBasePath.ShouldBeNull();
    }
}
