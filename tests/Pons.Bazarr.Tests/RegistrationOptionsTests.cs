using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Bazarr.Tests;

public sealed class RegistrationOptionsTests : ClientRegistrationContract<BazarrOptions, BazarrRegistrationOptions>
{
    protected override string ClientName => BazarrClient.HttpClientName;
    protected override void Add(IServiceCollection services, Action<BazarrOptions> configure,
        Action<BazarrRegistrationOptions> configureRegistration) => services.AddBazarr(configure, configureRegistration);
    protected override void Add(IServiceCollection services, IConfiguration configuration, string section,
        Action<BazarrRegistrationOptions> configureRegistration) => services.AddBazarr(configuration, section, configureRegistration);
    protected override void AddLegacy(IServiceCollection services, Action<BazarrOptions> configure) => services.AddBazarr(configure);
    protected override void AddLegacy(IServiceCollection services, IConfiguration configuration, string section) =>
        services.AddBazarr(configuration, section);
    protected override void ConfigureConnection(BazarrOptions o) { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = "test-value"; }
    protected override bool Enabled(BazarrRegistrationOptions options) => options.UseStandardResilience;
    protected override void SetEnabled(BazarrRegistrationOptions options, bool value) => options.UseStandardResilience = value;
    protected override void SetBodyTimeout(BazarrOptions options, TimeSpan value) => options.ResponseBodyTimeout = value;
    protected override TimeSpan BodyTimeout(BazarrOptions options) => options.ResponseBodyTimeout;
}
