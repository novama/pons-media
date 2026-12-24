using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Pons.Bazarr.Configuration;
using Pons.Internal;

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
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        public IServiceCollection AddBazarr(IConfiguration configuration, string sectionName)
        {
            return services.AddBazarr(configuration, sectionName, static _ => { });
        }

        /// <summary>Registers a client with startup validation and standard HTTP resilience.</summary>
        /// <param name="configure">Configures the server address and required API key.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        /// <remarks>Only GET operations are exposed. HTTP failures are retried by the pipeline;
        /// partial body reads are not retried. HTTP loggers are removed to avoid logging media queries.</remarks>
        public IServiceCollection AddBazarr(Action<BazarrOptions> configure)
        {
            return services.AddBazarr(configure, static _ => { });
        }

        /// <summary>Binds connection settings and consumes startup-only registration settings immediately.</summary>
        /// <param name="configuration">The application configuration; connection binding remains deferred.</param>
        /// <param name="sectionName">The connection-settings section name.</param>
        /// <param name="configureRegistration">Runs once immediately; this is not an IOptions or reload callback.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        public IServiceCollection AddBazarr(IConfiguration configuration, string sectionName,
            Action<BazarrRegistrationOptions> configureRegistration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);
            ArgumentNullException.ThrowIfNull(configureRegistration);
            return services.AddBazarr(options => configuration.GetSection(sectionName).Bind(options), configureRegistration);
        }

        /// <summary>Registers the client with explicit startup-only registration settings.</summary>
        /// <param name="configure">Configures connection settings when client options are resolved.</param>
        /// <param name="configureRegistration">Runs once immediately; its values are snapshotted before Pons services are added.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        /// <remarks>Disabling Pons resilience preserves application handlers, body deadlines, authentication,
        /// pacing and operation diagnostics. Replacement retry policies are owned by the application.</remarks>
        public IServiceCollection AddBazarr(Action<BazarrOptions> configure,
            Action<BazarrRegistrationOptions> configureRegistration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configure);
            ArgumentNullException.ThrowIfNull(configureRegistration);
            var registration = new BazarrRegistrationOptions();
            configureRegistration(registration);
            var useStandardResilience = registration.UseStandardResilience;
            if (!ClientResilienceRegistration.TryRegister(services, BazarrClient.HttpClientName, useStandardResilience))
            {
                services.Configure(configure);
                return services;
            }
            services.AddOptions<BazarrOptions>().Configure(configure).ValidateDataAnnotations().ValidateOnStart();
            services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<BazarrOptions>, BazarrOptionsValidator>());
            var client = services.AddHttpClient<BazarrClient>(BazarrClient.HttpClientName)
                .RemoveAllLoggers()
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
            ClientResilienceRegistration.Configure(client, useStandardResilience, BazarrClient.ConfigureSyncTimeout);
            services.TryAddTransient<IBazarrClient>(provider => provider.GetRequiredService<BazarrClient>());
            return services;
        }
    }
}
