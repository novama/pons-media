using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Omdb.Tests;

public sealed class RegistrationOptionsTests : ClientRegistrationContract<OmdbOptions, OmdbRegistrationOptions>
{
    protected override string ClientName => OmdbClient.HttpClientName;
    protected override void Add(IServiceCollection services, Action<OmdbOptions> configure,
        Action<OmdbRegistrationOptions> configureRegistration) => services.AddOmdb(configure, configureRegistration);
    protected override void Add(IServiceCollection services, IConfiguration configuration, string section,
        Action<OmdbRegistrationOptions> configureRegistration) => services.AddOmdb(configuration, section, configureRegistration);
    protected override void AddLegacy(IServiceCollection services, Action<OmdbOptions> configure) => services.AddOmdb(configure);
    protected override void AddLegacy(IServiceCollection services, IConfiguration configuration, string section) =>
        services.AddOmdb(configuration, section);
    protected override void ConfigureConnection(OmdbOptions o) { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = "test-value"; }
    protected override bool Enabled(OmdbRegistrationOptions options) => options.UseStandardResilience;
    protected override void SetEnabled(OmdbRegistrationOptions options, bool value) => options.UseStandardResilience = value;
    protected override void SetBodyTimeout(OmdbOptions options, TimeSpan value) => options.ResponseBodyTimeout = value;
    protected override TimeSpan BodyTimeout(OmdbOptions options) => options.ResponseBodyTimeout;
}
