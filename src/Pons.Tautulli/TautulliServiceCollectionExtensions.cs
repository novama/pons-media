using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Pons.Internal;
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
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        public IServiceCollection AddTautulli(IConfiguration configuration, string sectionName)
        {
            return services.AddTautulli(configuration, sectionName, static _ => { });
        }

        /// <summary>Registers a client with startup validation and standard HTTP resilience.</summary>
        /// <param name="configure">Configures the server address and required API key.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        /// <remarks>Only GET operations are exposed. HTTP failures are retried by the pipeline;
        /// partial body reads are not retried. HTTP loggers are removed to avoid logging media queries.</remarks>
        public IServiceCollection AddTautulli(Action<TautulliOptions> configure)
        {
            return services.AddTautulli(configure, static _ => { });
        }

        /// <summary>Binds connection settings and consumes startup-only registration settings immediately.</summary>
        /// <param name="configuration">The application configuration; connection binding remains deferred.</param>
        /// <param name="sectionName">The connection-settings section name.</param>
        /// <param name="configureRegistration">Runs once immediately; this is not an IOptions or reload callback.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        public IServiceCollection AddTautulli(IConfiguration configuration, string sectionName,
            Action<TautulliRegistrationOptions> configureRegistration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);
            ArgumentNullException.ThrowIfNull(configureRegistration);
            return services.AddTautulli(options => configuration.GetSection(sectionName).Bind(options), configureRegistration);
        }

        /// <summary>Registers the client with explicit startup-only registration settings.</summary>
        /// <param name="configure">Configures connection settings when client options are resolved.</param>
        /// <param name="configureRegistration">Runs once immediately; its values are snapshotted before Pons services are added.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        /// <remarks>Disabling Pons resilience preserves application handlers, body deadlines, authentication,
        /// pacing and operation diagnostics. Replacement retry policies are owned by the application.</remarks>
        public IServiceCollection AddTautulli(Action<TautulliOptions> configure,
            Action<TautulliRegistrationOptions> configureRegistration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configure);
            ArgumentNullException.ThrowIfNull(configureRegistration);
            var registration = new TautulliRegistrationOptions();
            configureRegistration(registration);
            var useStandardResilience = registration.UseStandardResilience;
            if (!ClientResilienceRegistration.TryRegister(services, TautulliClient.HttpClientName, useStandardResilience))
            {
                services.Configure(configure);
                return services;
            }
            services.AddOptions<TautulliOptions>().Configure(configure).ValidateDataAnnotations().ValidateOnStart();
            services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<TautulliOptions>, TautulliOptionsValidator>());
            var client = services.AddHttpClient<TautulliClient>(TautulliClient.HttpClientName)
                .RemoveAllLoggers();
            ClientResilienceRegistration.Configure(client, useStandardResilience);
            services.TryAddTransient<ITautulliClient>(provider => provider.GetRequiredService<TautulliClient>());
            return services;
        }
    }
}
