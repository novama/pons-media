using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Pons.OpenSubtitles.Tests;

public sealed class ServiceCollectionTests
{
    [Fact]
    public void DefaultPipeline_DoesNotFollowRedirectsWithTheApiKey()
    {
        using var provider = new ServiceCollection()
            .AddOpenSubtitles(o => { o.ApiKey = "key"; o.UserAgent = "Tests v1"; }).BuildServiceProvider();
        var handler = provider.GetRequiredService<IHttpMessageHandlerFactory>()
            .CreateHandler(OpenSubtitlesClient.HttpClientName);
        while (handler is DelegatingHandler delegating)
        {
            handler = delegating.InnerHandler!;
        }

        handler.ShouldBeOfType<HttpClientHandler>().AllowAutoRedirect.ShouldBeFalse();
    }

    [Fact]
    public void AddOpenSubtitles_FromConfiguration_BindsTheSectionAndRegistersOneClient()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["OpenSubtitles:ApiKey"] = "key",
            ["OpenSubtitles:UserAgent"] = "MyApp v1.0",
            ["OpenSubtitles:Username"] = "someone",
            ["OpenSubtitles:Password"] = "test-password",
        }).Build();
        using var provider = new ServiceCollection().AddOpenSubtitles(configuration, "OpenSubtitles").BuildServiceProvider();

        var options = provider.GetRequiredService<IOptions<OpenSubtitlesOptions>>().Value;

        (options.ApiKey, options.UserAgent, options.Username).ShouldBe(("key", "MyApp v1.0", "someone"));
        provider.GetRequiredService<OpenSubtitlesClient>().ShouldBeSameAs(provider.GetRequiredService<OpenSubtitlesClient>());
    }

    [Theory]
    [InlineData("", "MyApp v1.0", "ApiKey")]
    [InlineData("key", "", "UserAgent")]
    public void AddOpenSubtitles_MissingRequiredOption_FailsValidation(string apiKey, string userAgent, string member)
    {
        using var provider = new ServiceCollection()
            .AddOpenSubtitles(o => (o.ApiKey, o.UserAgent) = (apiKey, userAgent))
            .BuildServiceProvider();

        var error = Should.Throw<OptionsValidationException>(() => provider.GetRequiredService<IOptions<OpenSubtitlesOptions>>().Value);

        error.Message.ShouldContain(member);
    }
}
