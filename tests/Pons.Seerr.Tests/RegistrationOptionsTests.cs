using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Seerr.Tests;

public sealed class RegistrationOptionsTests : ClientRegistrationContract<SeerrOptions, SeerrRegistrationOptions>
{
    protected override string ClientName => SeerrClient.HttpClientName;
    protected override void Add(IServiceCollection services, Action<SeerrOptions> configure,
        Action<SeerrRegistrationOptions> configureRegistration) => services.AddSeerr(configure, configureRegistration);
    protected override void Add(IServiceCollection services, IConfiguration configuration, string section,
        Action<SeerrRegistrationOptions> configureRegistration) => services.AddSeerr(configuration, section, configureRegistration);
    protected override void AddLegacy(IServiceCollection services, Action<SeerrOptions> configure) => services.AddSeerr(configure);
    protected override void AddLegacy(IServiceCollection services, IConfiguration configuration, string section) =>
        services.AddSeerr(configuration, section);
    protected override void ConfigureConnection(SeerrOptions o) { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = "test-value"; }
    protected override bool Enabled(SeerrRegistrationOptions options) => options.UseStandardResilience;
    protected override void SetEnabled(SeerrRegistrationOptions options, bool value) => options.UseStandardResilience = value;
    protected override void SetBodyTimeout(SeerrOptions options, TimeSpan value) => options.ResponseBodyTimeout = value;
    protected override TimeSpan BodyTimeout(SeerrOptions options) => options.ResponseBodyTimeout;
}
