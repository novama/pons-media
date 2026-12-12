using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Options;

namespace Pons.Seerr.Tests;

public sealed class RegistrationTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("create")]
    [InlineData("update")]
    [InlineData("approve")]
    [InlineData("decline")]
    [InlineData("retry")]
    [InlineData("delete")]
    [InlineData("get")]
    public async Task DefaultResilience_RetriesOnlyReads(string operation)
    {
        using var handler = new AttemptsHandler();
        var services = new ServiceCollection();
        services.AddSeerr(o => { o.BaseAddress = new Uri("https://example.test/"); o.ApiKey = "test-key"; });
        services.AddHttpClient(SeerrClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(SeerrClient.HttpClientName + "-standard", o =>
        {
            o.Retry.Delay = TimeSpan.Zero;
            o.Retry.UseJitter = false;
            o.Retry.MaxRetryAttempts = 1;
        });
        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<ISeerrClient>();

        if (operation == "get")
        {
            await client.GetSystemStatusAsync(cancellationToken: Token);
            handler.Calls.ShouldBe(2);
        }
        else
        {
            var error = await Should.ThrowAsync<SeerrException>(() => MutationTests.Invoke(client, operation, Token));
            error.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
            handler.Calls.ShouldBe(1);
        }
    }

    [Fact]
    public void DefaultPrimaryHandler_DisablesRedirects()
    {
        var services = new ServiceCollection();
        services.AddSeerr(o => { o.BaseAddress = new Uri("https://example.test/"); o.ApiKey = "test-key"; });
        bool? redirects = null;
        services.Configure<HttpClientFactoryOptions>(SeerrClient.HttpClientName, o =>
            o.HttpMessageHandlerBuilderActions.Add(builder =>
                redirects = ((HttpClientHandler)builder.PrimaryHandler).AllowAutoRedirect));
        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<ISeerrClient>().ShouldNotBeNull();

        redirects.ShouldBe(false);
    }

    [Fact]
    public void ConfigurationOverload_BindsAndValidatesAtStartup()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Custom:BaseAddress"] = "https://example.test/proxy",
            ["Custom:ApiKey"] = "example-key",
        }).Build();
        var services = new ServiceCollection();
        services.AddSeerr(configuration, "Custom");
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        provider.GetRequiredService<IStartupValidator>().Validate();

        provider.GetRequiredService<ISeerrClient>().ShouldBeOfType<SeerrClient>();
        provider.GetRequiredService<SeerrClient>().ShouldNotBeNull();
    }

    [Theory]
    [InlineData("missing-key")]
    [InlineData("control-key")]
    [InlineData("base-query")]
    [InlineData("base-credentials")]
    [InlineData("timeout")]
    public void InvalidOptions_FailAtStartupAndDirectConstruction(string invalid)
    {
        var options = new SeerrOptions { BaseAddress = new Uri("https://example.test/"), ApiKey = "key" };
        switch (invalid)
        {
            case "missing-key":
                options.ApiKey = " ";
                break;
            case "control-key":
                options.ApiKey = "bad\r\nheader";
                break;
            case "base-query":
                options.BaseAddress = new Uri("https://example.test/?key=secret");
                break;
            case "base-credentials":
                options.BaseAddress = new Uri("https://user:password@example.test/");
                break;
            case "timeout":
                options.ResponseBodyTimeout = TimeSpan.Zero;
                break;
        }
        using var http = new HttpClient();
        Should.Throw<OptionsValidationException>(() => new SeerrClient(http, Options.Create(options)));
        var services = new ServiceCollection();
        services.AddSeerr(o => { o.BaseAddress = options.BaseAddress; o.ApiKey = options.ApiKey; o.ResponseBodyTimeout = options.ResponseBodyTimeout; });
        using var provider = services.BuildServiceProvider();

        Should.Throw<OptionsValidationException>(() => provider.GetRequiredService<IStartupValidator>().Validate());
    }

    private sealed class AttemptsHandler : HttpMessageHandler
    {
        internal int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(new HttpResponseMessage(Calls == 1 ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.OK)
            {
                Content = new StringContent("{}"),
            });
        }
    }
}
