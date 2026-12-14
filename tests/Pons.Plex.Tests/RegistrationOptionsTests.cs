using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Plex.Tests;

public sealed class RegistrationOptionsTests : ClientRegistrationContract<PlexOptions, PlexRegistrationOptions>
{
    protected override string ClientName => PlexClient.HttpClientName;
    protected override void Add(IServiceCollection services, Action<PlexOptions> configure,
        Action<PlexRegistrationOptions> configureRegistration) => services.AddPlex(configure, configureRegistration);
    protected override void Add(IServiceCollection services, IConfiguration configuration, string section,
        Action<PlexRegistrationOptions> configureRegistration) => services.AddPlex(configuration, section, configureRegistration);
    protected override void AddLegacy(IServiceCollection services, Action<PlexOptions> configure) => services.AddPlex(configure);
    protected override void AddLegacy(IServiceCollection services, IConfiguration configuration, string section) =>
        services.AddPlex(configuration, section);
    protected override void ConfigureConnection(PlexOptions o) { o.BaseAddress = new Uri("https://private-server.test/"); o.Token = "test-value"; o.ClientIdentifier = "test-value"; o.Product = "test-value"; }
    protected override bool Enabled(PlexRegistrationOptions options) => options.UseStandardResilience;
    protected override void SetEnabled(PlexRegistrationOptions options, bool value) => options.UseStandardResilience = value;
    protected override void SetBodyTimeout(PlexOptions options, TimeSpan value) => options.ResponseBodyTimeout = value;
    protected override TimeSpan BodyTimeout(PlexOptions options) => options.ResponseBodyTimeout;
}
