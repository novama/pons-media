using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.OpenSubtitles.Tests;

public sealed class RegistrationOptionsTests : ClientRegistrationContract<OpenSubtitlesOptions, OpenSubtitlesRegistrationOptions>
{
    protected override string ClientName => OpenSubtitlesClient.HttpClientName;
    protected override void Add(IServiceCollection services, Action<OpenSubtitlesOptions> configure,
        Action<OpenSubtitlesRegistrationOptions> configureRegistration) => services.AddOpenSubtitles(configure, configureRegistration);
    protected override void Add(IServiceCollection services, IConfiguration configuration, string section,
        Action<OpenSubtitlesRegistrationOptions> configureRegistration) => services.AddOpenSubtitles(configuration, section, configureRegistration);
    protected override void AddLegacy(IServiceCollection services, Action<OpenSubtitlesOptions> configure) => services.AddOpenSubtitles(configure);
    protected override void AddLegacy(IServiceCollection services, IConfiguration configuration, string section) =>
        services.AddOpenSubtitles(configuration, section);
    protected override void ConfigureConnection(OpenSubtitlesOptions o) { o.ApiKey = "test-value"; o.UserAgent = "test-value" + "/1"; o.MinRequestInterval = TimeSpan.Zero; }
    protected override bool Enabled(OpenSubtitlesRegistrationOptions options) => options.UseStandardResilience;
    protected override void SetEnabled(OpenSubtitlesRegistrationOptions options, bool value) => options.UseStandardResilience = value;
    protected override void SetBodyTimeout(OpenSubtitlesOptions options, TimeSpan value) => options.ResponseBodyTimeout = value;
    protected override TimeSpan BodyTimeout(OpenSubtitlesOptions options) => options.ResponseBodyTimeout;
}
