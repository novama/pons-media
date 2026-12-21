using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Pons.Internal;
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
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        public IServiceCollection AddSonarr(IConfiguration configuration, string sectionName)
        {
            return services.AddSonarr(configuration, sectionName, static _ => { });
        }

        /// <summary>Registers a client with startup validation and standard HTTP resilience.</summary>
        /// <param name="configure">Configures the server address and required API key.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        /// <remarks>GET failures may be retried. Explicit writes are not automatically retried;
        /// partial body reads are not retried. HTTP loggers are removed to avoid logging media queries.</remarks>
        public IServiceCollection AddSonarr(Action<SonarrOptions> configure)
        {
            return services.AddSonarr(configure, static _ => { });
        }

        /// <summary>Binds connection settings and consumes startup-only registration settings immediately.</summary>
        /// <param name="configuration">The application configuration; connection binding remains deferred.</param>
        /// <param name="sectionName">The connection-settings section name.</param>
        /// <param name="configureRegistration">Runs once immediately; this is not an IOptions or reload callback.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        public IServiceCollection AddSonarr(IConfiguration configuration, string sectionName,
            Action<SonarrRegistrationOptions> configureRegistration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);
            ArgumentNullException.ThrowIfNull(configureRegistration);
            return services.AddSonarr(options => configuration.GetSection(sectionName).Bind(options), configureRegistration);
        }

        /// <summary>Registers the client with explicit startup-only registration settings.</summary>
        /// <param name="configure">Configures connection settings when client options are resolved.</param>
        /// <param name="configureRegistration">Runs once immediately; its values are snapshotted before Pons services are added.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        /// <remarks>Disabling Pons resilience preserves application handlers, body deadlines, authentication,
        /// pacing and operation diagnostics. Replacement retry policies are owned by the application.</remarks>
        public IServiceCollection AddSonarr(Action<SonarrOptions> configure,
            Action<SonarrRegistrationOptions> configureRegistration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configure);
            ArgumentNullException.ThrowIfNull(configureRegistration);
            var registration = new SonarrRegistrationOptions();
            configureRegistration(registration);
            var useStandardResilience = registration.UseStandardResilience;
            if (!ClientResilienceRegistration.TryRegister(services, SonarrClient.HttpClientName, useStandardResilience))
            {
                services.Configure(configure);
                return services;
            }
            services.AddOptions<SonarrOptions>().Configure(configure).ValidateDataAnnotations().ValidateOnStart();
            services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<SonarrOptions>, SonarrOptionsValidator>());
            var client = services.AddHttpClient<SonarrClient>(SonarrClient.HttpClientName)
                .RemoveAllLoggers()
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
            ClientResilienceRegistration.Configure(client, useStandardResilience,
                ClientResilienceRegistration.ConfigureInteractiveReleaseSearch);
            services.TryAddTransient<ISonarrClient>(provider => provider.GetRequiredService<SonarrClient>());
            return services;
        }
    }
}
