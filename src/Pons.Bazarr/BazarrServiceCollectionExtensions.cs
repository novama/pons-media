using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Http.Resilience;
using Pons.Bazarr.Configuration;

namespace Pons.Bazarr;

/// <summary>Registers the Bazarr client and its interface.</summary>
public static class BazarrServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Binds settings from configuration and registers the client.</summary>
        /// <param name="configuration">The application configuration.</param>
        /// <param name="sectionName">The section containing connection settings.</param>
        /// <returns>The service collection.</returns>
        public IServiceCollection AddBazarr(IConfiguration configuration, string sectionName)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);
            return services.AddBazarr(options => configuration.GetSection(sectionName).Bind(options));
        }

        /// <summary>Registers a client with startup validation and standard HTTP resilience.</summary>
        /// <param name="configure">Configures the server address and required API key.</param>
        /// <returns>The service collection.</returns>
        /// <remarks>Only GET operations are exposed. HTTP failures are retried by the pipeline;
        /// partial body reads are not retried. HTTP loggers are removed to avoid logging media queries.</remarks>
        public IServiceCollection AddBazarr(Action<BazarrOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configure);
            services.AddOptions<BazarrOptions>().Configure(configure).ValidateDataAnnotations().ValidateOnStart();
            services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<BazarrOptions>, BazarrOptionsValidator>());
            services.AddHttpClient<BazarrClient>(BazarrClient.HttpClientName)
                .RemoveAllLoggers()
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false })
                .AddStandardResilienceHandler(options => options.Retry.DisableForUnsafeHttpMethods());
            services.TryAddTransient<IBazarrClient>(provider => provider.GetRequiredService<BazarrClient>());
            return services;
        }
    }
}
