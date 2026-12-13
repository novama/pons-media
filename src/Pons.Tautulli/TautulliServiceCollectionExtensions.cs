using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Pons.Tautulli.Configuration;

namespace Pons.Tautulli;

/// <summary>Registers the Tautulli client and its interface.</summary>
public static class TautulliServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Binds settings from configuration and registers the client.</summary>
        /// <param name="configuration">The application configuration.</param>
        /// <param name="sectionName">The section containing connection settings.</param>
        /// <returns>The service collection.</returns>
        public IServiceCollection AddTautulli(IConfiguration configuration, string sectionName)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);
            return services.AddTautulli(options => configuration.GetSection(sectionName).Bind(options));
        }

        /// <summary>Registers a client with startup validation and standard HTTP resilience.</summary>
        /// <param name="configure">Configures the server address and required API key.</param>
        /// <returns>The service collection.</returns>
        /// <remarks>Only GET operations are exposed. HTTP failures are retried by the pipeline;
        /// partial body reads are not retried. HTTP loggers are removed to avoid logging media queries.</remarks>
        public IServiceCollection AddTautulli(Action<TautulliOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configure);
            services.AddOptions<TautulliOptions>().Configure(configure).ValidateDataAnnotations().ValidateOnStart();
            services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<TautulliOptions>, TautulliOptionsValidator>());
            services.AddHttpClient<TautulliClient>(TautulliClient.HttpClientName)
                .RemoveAllLoggers()
                .AddStandardResilienceHandler(options => options.Retry.DisableForUnsafeHttpMethods());
            services.TryAddTransient<ITautulliClient>(provider => provider.GetRequiredService<TautulliClient>());
            return services;
        }
    }
}
