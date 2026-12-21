using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Pons.Omdb.Tests;

public sealed class OptionsTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("key\r\nprivate")]
    public void InvalidKeys_FailResolutionWithoutEchoingValues(string key)
    {
        var services = new ServiceCollection();
        services.AddOmdb(o => o.ApiKey = key);
        using var provider = services.BuildServiceProvider();

        var error = Should.Throw<OptionsValidationException>(() => provider.GetRequiredService<IOmdbClient>());

        error.Message.ShouldNotContain("private");
    }

    [Theory]
    [InlineData("http://example.test/")]
    [InlineData("https://user:password@example.test/")]
    [InlineData("https://example.test/?secret=value")]
    [InlineData("https://example.test/#fragment")]
    [InlineData("/relative")]
    public void InvalidAddresses_AreRejected(string value)
    {
        using var http = new HttpClient();
        Should.Throw<OptionsValidationException>(() => new OmdbClient(http, Options.Create(new OmdbOptions
        {
            ApiKey = "test",
            BaseAddress = new Uri(value, UriKind.RelativeOrAbsolute),
        })));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(4294967295L)]
    public void InvalidBodyDeadlines_AreRejected(long milliseconds)
    {
        using var http = new HttpClient();
        Should.Throw<OptionsValidationException>(() => new OmdbClient(http, Options.Create(new OmdbOptions
        {
            ApiKey = "test",
            ResponseBodyTimeout = TimeSpan.FromMilliseconds(milliseconds),
        })));
    }

    [Fact]
    public void ConfigurationRegistration_BindsAndRejectsInvalidStartupOptions()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Omdb:ApiKey"] = "test-key",
            ["Omdb:ResponseBodyTimeout"] = "00:00:09",
        }).Build();
        var services = new ServiceCollection();
        services.AddOmdb(configuration, OmdbOptions.SectionName);
        using var provider = services.BuildServiceProvider();

        var options = provider.GetRequiredService<IOptions<OmdbOptions>>().Value;
        options.ApiKey.ShouldBe("test-key");
        options.BaseAddress.ShouldBe(new Uri("https://www.omdbapi.com/"));
        options.ResponseBodyTimeout.ShouldBe(TimeSpan.FromSeconds(9));
        var startup = provider.GetRequiredService<IStartupValidator>();
        startup.Validate();
    }

    [Fact]
    public void EmptyConfiguration_FailsStartupValidation()
    {
        var services = new ServiceCollection();
        services.AddOmdb(new ConfigurationBuilder().Build(), "Omdb");
        using var provider = services.BuildServiceProvider();

        Should.Throw<OptionsValidationException>(() => provider.GetRequiredService<IStartupValidator>().Validate());
    }
}
