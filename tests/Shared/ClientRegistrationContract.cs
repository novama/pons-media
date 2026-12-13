using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;

namespace Pons.Testing;

public abstract class ClientRegistrationContract<TConnection, TRegistration>
    where TConnection : class
    where TRegistration : class, new()
{
    protected abstract string ClientName { get; }
    protected abstract void Add(IServiceCollection services, Action<TConnection> configure,
        Action<TRegistration> configureRegistration);
    protected abstract void Add(IServiceCollection services, IConfiguration configuration, string section,
        Action<TRegistration> configureRegistration);
    protected abstract void AddLegacy(IServiceCollection services, Action<TConnection> configure);
    protected abstract void AddLegacy(IServiceCollection services, IConfiguration configuration, string section);
    protected abstract void ConfigureConnection(TConnection options);
    protected abstract bool Enabled(TRegistration options);
    protected abstract void SetEnabled(TRegistration options, bool value);
    protected abstract TimeSpan BodyTimeout(TConnection options);

    [Fact]
    public void RegistrationOptions_DefaultToStandardResilience() => Enabled(new TRegistration()).ShouldBeTrue();

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LegacyOverloads_KeepStandardResilience(bool configurationStyle)
    {
        var services = new ServiceCollection();
        if (configurationStyle)
        {
            AddLegacy(services, new ConfigurationBuilder().Build(), "Connection");
            services.Configure<TConnection>(ConfigureConnection);
        }
        else
        {
            AddLegacy(services, ConfigureConnection);
        }
        using var provider = services.BuildServiceProvider();
        CountResilienceHandlers(provider).ShouldBe(1);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RegistrationCallback_IsEagerAndRunsOnce_ConnectionCallbackIsDeferred(bool configurationStyle)
    {
        var services = new ServiceCollection();
        var registrationCalls = 0;
        var connectionCalls = 0;
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Connection:ResponseBodyTimeout"] = "00:00:07",
        }).Build();
        if (configurationStyle)
        {
            Add(services, configuration, "Connection", registration =>
            {
                registrationCalls++;
                SetEnabled(registration, false);
            });
            services.Configure<TConnection>(options => { connectionCalls++; ConfigureConnection(options); });
        }
        else
        {
            Add(services, options => { connectionCalls++; ConfigureConnection(options); }, registration =>
            {
                registrationCalls++;
                SetEnabled(registration, false);
            });
        }

        registrationCalls.ShouldBe(1);
        connectionCalls.ShouldBe(0);
        configuration["Connection:ResponseBodyTimeout"] = "00:00:09";
        using var provider = services.BuildServiceProvider();
        var connection = provider.GetRequiredService<IOptions<TConnection>>().Value;
        connectionCalls.ShouldBe(1);
        if (configurationStyle)
        {
            BodyTimeout(connection).ShouldBe(TimeSpan.FromSeconds(9));
        }
        CountResilienceHandlers(provider).ShouldBe(0);
        registrationCalls.ShouldBe(1);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void RegistrationValues_AreSnapshotted(bool enabled, bool configurationStyle)
    {
        var services = new ServiceCollection();
        TRegistration? retained = null;
        void Registration(TRegistration options)
        {
            SetEnabled(options, enabled);
            retained = options;
        }
        if (configurationStyle)
        {
            Add(services, new ConfigurationBuilder().Build(), "Connection", Registration);
            services.Configure<TConnection>(ConfigureConnection);
        }
        else
        {
            Add(services, ConfigureConnection, Registration);
        }
        SetEnabled(retained!, !enabled);

        using var provider = services.BuildServiceProvider();
        CountResilienceHandlers(provider).ShouldBe(enabled ? 1 : 0);
    }

    [Fact]
    public void ApplicationOwnedResilience_IsPreservedWhenPonsOptsOut()
    {
        var services = new ServiceCollection();
        services.AddHttpClient(ClientName).AddResilienceHandler("application", builder =>
            builder.AddRetry(new HttpRetryStrategyOptions()));
        Add(services, ConfigureConnection, registration => SetEnabled(registration, false));

        using var provider = services.BuildServiceProvider();
        CountResilienceHandlers(provider).ShouldBe(1);
    }

    [Fact]
    public void ApplicationWideResilience_IsPreservedWhenPonsOptsOut()
    {
        var services = new ServiceCollection();
        services.ConfigureHttpClientDefaults(client => client.AddStandardResilienceHandler());
        Add(services, ConfigureConnection, registration => SetEnabled(registration, false));

        using var provider = services.BuildServiceProvider();
        CountResilienceHandlers(provider).ShouldBe(1);
    }

    [Fact]
    public void RegistrationFailure_PropagatesBeforePonsAddsServices()
    {
        var services = new ServiceCollection();
        var error = new InvalidOperationException("Synthetic registration failure.");

        var caught = Should.Throw<InvalidOperationException>(() => Add(services, ConfigureConnection, _ => throw error));

        caught.ShouldBeSameAs(error);
        services.ShouldBeEmpty();
    }

    [Fact]
    public void InvalidArguments_AreRejectedBeforeRegistrationCallback()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();
        var called = false;
        void Registration(TRegistration _) => called = true;

        Should.Throw<ArgumentNullException>(() => Add(null!, ConfigureConnection, Registration)).ParamName.ShouldBe("services");
        Should.Throw<ArgumentNullException>(() => Add(services, null!, Registration)).ParamName.ShouldBe("configure");
        Should.Throw<ArgumentNullException>(() => Add(services, ConfigureConnection, null!)).ParamName.ShouldBe("configureRegistration");
        Should.Throw<ArgumentNullException>(() => Add(services, null!, "Connection", Registration)).ParamName.ShouldBe("configuration");
        Should.Throw<ArgumentException>(() => Add(services, configuration, " ", Registration)).ParamName.ShouldBe("sectionName");
        Should.Throw<ArgumentNullException>(() => Add(services, configuration, "Connection", null!)).ParamName.ShouldBe("configureRegistration");
        called.ShouldBeFalse();
        services.ShouldBeEmpty();
    }

    private int CountResilienceHandlers(IServiceProvider provider)
    {
        // Creating a handler builds the named pipeline without sending a request or resolving a client.
        var handler = provider.GetRequiredService<IHttpMessageHandlerFactory>().CreateHandler(ClientName);
        var count = 0;
        while (handler is DelegatingHandler delegating)
        {
            if (handler is ResilienceHandler)
            {
                count++;
            }
            handler = delegating.InnerHandler!;
        }
        return count;
    }
}
