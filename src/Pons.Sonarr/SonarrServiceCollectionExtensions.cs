using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Http.Resilience;
using Pons.Sonarr.Configuration;

namespace Pons.Sonarr;

/// <summary>Registers the Sonarr client and its interface.</summary>
public static class SonarrServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Binds settings from configuration and registers the client.</summary>
        /// <param name="configuration">The application configuration.</param>
        /// <param name="sectionName">The section containing connection settings.</param>
        /// <returns>The service collection.</returns>
        public IServiceCollection AddSonarr(IConfiguration configuration, string sectionName)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);
            return services.AddSonarr(options => configuration.GetSection(sectionName).Bind(options));
        }

        /// <summary>Registers a client with startup validation and standard HTTP resilience.</summary>
        /// <param name="configure">Configures the server address and required API key.</param>
        /// <returns>The service collection.</returns>
        /// <remarks>GET failures may be retried. Explicit writes are not automatically retried;
        /// partial body reads are not retried. HTTP loggers are removed to avoid logging media queries.</remarks>
        public IServiceCollection AddSonarr(Action<SonarrOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configure);
            services.AddOptions<SonarrOptions>().Configure(configure).ValidateDataAnnotations().ValidateOnStart();
            services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<SonarrOptions>, SonarrOptionsValidator>());
            services.AddHttpClient<SonarrClient>(SonarrClient.HttpClientName)
                .RemoveAllLoggers()
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false })
                .AddStandardResilienceHandler(options => options.Retry.DisableForUnsafeHttpMethods());
            services.TryAddTransient<ISonarrClient>(provider => provider.GetRequiredService<SonarrClient>());
            return services;
        }
    }
}
