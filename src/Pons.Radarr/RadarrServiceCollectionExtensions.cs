using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Http.Resilience;
using Pons.Radarr.Configuration;

namespace Pons.Radarr;

/// <summary>Registers the Radarr client and its interface.</summary>
public static class RadarrServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Binds settings from configuration and registers the client.</summary>
        /// <param name="configuration">The application configuration.</param>
        /// <param name="sectionName">The section containing connection settings.</param>
        /// <returns>The service collection.</returns>
        public IServiceCollection AddRadarr(IConfiguration configuration, string sectionName)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);
            return services.AddRadarr(options => configuration.GetSection(sectionName).Bind(options));
        }

        /// <summary>Registers a client with startup validation and standard HTTP resilience.</summary>
        /// <param name="configure">Configures the server address and required API key.</param>
        /// <returns>The service collection.</returns>
        /// <remarks>GET failures may be retried. Explicit writes are not automatically retried;
        /// partial body reads are not retried. HTTP loggers are removed to avoid logging media queries.</remarks>
        public IServiceCollection AddRadarr(Action<RadarrOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configure);
            services.AddOptions<RadarrOptions>().Configure(configure).ValidateDataAnnotations().ValidateOnStart();
            services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<RadarrOptions>, RadarrOptionsValidator>());
            services.AddHttpClient<RadarrClient>(RadarrClient.HttpClientName)
                .RemoveAllLoggers()
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false })
                .AddStandardResilienceHandler(options => options.Retry.DisableForUnsafeHttpMethods());
            services.TryAddTransient<IRadarrClient>(provider => provider.GetRequiredService<RadarrClient>());
            return services;
        }
    }
}
