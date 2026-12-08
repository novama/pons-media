using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Pons.Tmdb.Tests;

public sealed class ServiceCollectionTests
{
    [Fact]
    public void AddTmdb_FromConfiguration_BindsTheSectionAndRegistersTheClient()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Tmdb:AccessToken"] = "token",
            ["Tmdb:Language"] = "es-MX",
        }).Build();
        using var provider = new ServiceCollection().AddTmdb(configuration, "Tmdb").BuildServiceProvider();

        var options = provider.GetRequiredService<IOptions<TmdbOptions>>().Value;

        (options.AccessToken, options.Language).ShouldBe(("token", "es-MX"));
        provider.GetRequiredService<TmdbClient>().ShouldNotBeNull();
    }

    [Fact]
    public void AddTmdb_WithoutAccessToken_FailsValidation()
    {
        using var provider = new ServiceCollection().AddTmdb(_ => { }).BuildServiceProvider();

        var error = Should.Throw<OptionsValidationException>(() => provider.GetRequiredService<IOptions<TmdbOptions>>().Value);

        error.Message.ShouldContain("AccessToken");
    }
}
