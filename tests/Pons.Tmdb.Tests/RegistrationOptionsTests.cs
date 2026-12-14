using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Tmdb.Tests;

public sealed class RegistrationOptionsTests : ClientRegistrationContract<TmdbOptions, TmdbRegistrationOptions>
{
    protected override string ClientName => TmdbClient.HttpClientName;
    protected override void Add(IServiceCollection services, Action<TmdbOptions> configure,
        Action<TmdbRegistrationOptions> configureRegistration) => services.AddTmdb(configure, configureRegistration);
    protected override void Add(IServiceCollection services, IConfiguration configuration, string section,
        Action<TmdbRegistrationOptions> configureRegistration) => services.AddTmdb(configuration, section, configureRegistration);
    protected override void AddLegacy(IServiceCollection services, Action<TmdbOptions> configure) => services.AddTmdb(configure);
    protected override void AddLegacy(IServiceCollection services, IConfiguration configuration, string section) =>
        services.AddTmdb(configuration, section);
    protected override void ConfigureConnection(TmdbOptions o) { o.AccessToken = "test-value"; }
    protected override bool Enabled(TmdbRegistrationOptions options) => options.UseStandardResilience;
    protected override void SetEnabled(TmdbRegistrationOptions options, bool value) => options.UseStandardResilience = value;
    protected override void SetBodyTimeout(TmdbOptions options, TimeSpan value) => options.ResponseBodyTimeout = value;
    protected override TimeSpan BodyTimeout(TmdbOptions options) => options.ResponseBodyTimeout;
}
