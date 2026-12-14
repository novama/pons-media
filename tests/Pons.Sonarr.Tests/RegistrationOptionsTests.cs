using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Sonarr.Tests;

public sealed class RegistrationOptionsTests : ClientRegistrationContract<SonarrOptions, SonarrRegistrationOptions>
{
    protected override string ClientName => SonarrClient.HttpClientName;
    protected override void Add(IServiceCollection services, Action<SonarrOptions> configure,
        Action<SonarrRegistrationOptions> configureRegistration) => services.AddSonarr(configure, configureRegistration);
    protected override void Add(IServiceCollection services, IConfiguration configuration, string section,
        Action<SonarrRegistrationOptions> configureRegistration) => services.AddSonarr(configuration, section, configureRegistration);
    protected override void AddLegacy(IServiceCollection services, Action<SonarrOptions> configure) => services.AddSonarr(configure);
    protected override void AddLegacy(IServiceCollection services, IConfiguration configuration, string section) =>
        services.AddSonarr(configuration, section);
    protected override void ConfigureConnection(SonarrOptions o) { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = "test-value"; }
    protected override bool Enabled(SonarrRegistrationOptions options) => options.UseStandardResilience;
    protected override void SetEnabled(SonarrRegistrationOptions options, bool value) => options.UseStandardResilience = value;
    protected override void SetBodyTimeout(SonarrOptions options, TimeSpan value) => options.ResponseBodyTimeout = value;
    protected override TimeSpan BodyTimeout(SonarrOptions options) => options.ResponseBodyTimeout;
}
