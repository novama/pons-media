using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Radarr.Tests;

public sealed class RegistrationOptionsTests : ClientRegistrationContract<RadarrOptions, RadarrRegistrationOptions>
{
    protected override string ClientName => RadarrClient.HttpClientName;
    protected override void Add(IServiceCollection services, Action<RadarrOptions> configure,
        Action<RadarrRegistrationOptions> configureRegistration) => services.AddRadarr(configure, configureRegistration);
    protected override void Add(IServiceCollection services, IConfiguration configuration, string section,
        Action<RadarrRegistrationOptions> configureRegistration) => services.AddRadarr(configuration, section, configureRegistration);
    protected override void AddLegacy(IServiceCollection services, Action<RadarrOptions> configure) => services.AddRadarr(configure);
    protected override void AddLegacy(IServiceCollection services, IConfiguration configuration, string section) =>
        services.AddRadarr(configuration, section);
    protected override void ConfigureConnection(RadarrOptions o) { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = "test-value"; }
    protected override bool Enabled(RadarrRegistrationOptions options) => options.UseStandardResilience;
    protected override void SetEnabled(RadarrRegistrationOptions options, bool value) => options.UseStandardResilience = value;
    protected override void SetBodyTimeout(RadarrOptions options, TimeSpan value) => options.ResponseBodyTimeout = value;
    protected override TimeSpan BodyTimeout(RadarrOptions options) => options.ResponseBodyTimeout;
}
