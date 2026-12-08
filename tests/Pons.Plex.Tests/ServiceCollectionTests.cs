using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Pons.Plex.Tests;

public sealed class ServiceCollectionTests
{
    [Fact]
    public void AddPlex_FromConfiguration_BindsTheSectionAndRegistersTheClient()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Plex:BaseAddress"] = "http://plex.test:32400/",
            ["Plex:Token"] = "token",
            ["Plex:ClientIdentifier"] = "client-1",
            ["Plex:Product"] = "PonsTests",
        }).Build();
        using var provider = new ServiceCollection().AddPlex(configuration, "Plex").BuildServiceProvider();

        var options = provider.GetRequiredService<IOptions<PlexOptions>>().Value;

        (options.BaseAddress!.Port, options.Token, options.ClientIdentifier, options.Product)
            .ShouldBe((32400, "token", "client-1", "PonsTests"));
        provider.GetRequiredService<PlexClient>().ShouldNotBeNull();
    }

    [Fact]
    public void AddPlex_WithoutRequiredSettings_FailsValidation()
    {
        using var provider = new ServiceCollection().AddPlex(_ => { }).BuildServiceProvider();

        var error = Should.Throw<OptionsValidationException>(() => provider.GetRequiredService<IOptions<PlexOptions>>().Value);

        error.Message.ShouldContain("BaseAddress");
        error.Message.ShouldContain("Token");
        error.Message.ShouldContain("ClientIdentifier");
        error.Message.ShouldContain("Product");
    }
}
