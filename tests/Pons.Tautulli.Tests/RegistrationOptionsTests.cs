using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Tautulli.Tests;

public sealed class RegistrationOptionsTests : ClientRegistrationContract<TautulliOptions, TautulliRegistrationOptions>
{
    protected override string ClientName => TautulliClient.HttpClientName;
    protected override void Add(IServiceCollection services, Action<TautulliOptions> configure,
        Action<TautulliRegistrationOptions> configureRegistration) => services.AddTautulli(configure, configureRegistration);
    protected override void Add(IServiceCollection services, IConfiguration configuration, string section,
        Action<TautulliRegistrationOptions> configureRegistration) => services.AddTautulli(configuration, section, configureRegistration);
    protected override void AddLegacy(IServiceCollection services, Action<TautulliOptions> configure) => services.AddTautulli(configure);
    protected override void AddLegacy(IServiceCollection services, IConfiguration configuration, string section) =>
        services.AddTautulli(configuration, section);
    protected override void ConfigureConnection(TautulliOptions o) { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = "test-value"; }
    protected override bool Enabled(TautulliRegistrationOptions options) => options.UseStandardResilience;
    protected override void SetEnabled(TautulliRegistrationOptions options, bool value) => options.UseStandardResilience = value;
    protected override void SetBodyTimeout(TautulliOptions options, TimeSpan value) => options.ResponseBodyTimeout = value;
    protected override TimeSpan BodyTimeout(TautulliOptions options) => options.ResponseBodyTimeout;
}
