using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Pons.Internal;
using Pons.Tmdb.Configuration;

namespace Pons.Tmdb;

/// <summary>Registers the TMDB client.</summary>
public static class TmdbServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        ///     Binds <see cref="TmdbOptions" /> from a configuration section and registers <see cref="TmdbClient" />.
        /// </summary>
        /// <param name="configuration">The configuration that has the section.</param>
        /// <param name="sectionName">The key of the section, such as <c>Tmdb</c>.</param>
        /// <returns>The services, for chaining.</returns>
        /// <remarks><inheritdoc cref="AddTmdb(IServiceCollection, Action{TmdbOptions})" path="/remarks" /></remarks>
        public IServiceCollection AddTmdb(IConfiguration configuration, string sectionName)
        {
            return services.AddTmdb(configuration, sectionName, static _ => { });
        }

        /// <summary>Configures <see cref="TmdbOptions" /> in code and registers <see cref="TmdbClient" />.</summary>
        /// <param name="configure">Sets the options, at least <see cref="TmdbOptions.AccessToken" />.</param>
        /// <returns>The services, for chaining.</returns>
        /// <remarks>
        ///     The options are validated when the host starts (<see cref="OptionsValidationException" /> without an
        ///     access token). The client's <see cref="HttpClient" /> has the standard resilience pipeline: retries with
        ///     backoff for 5xx, 429 and timeouts, a circuit breaker and timeouts per attempt and in total.
        /// </remarks>
        public IServiceCollection AddTmdb(Action<TmdbOptions> configure)
        {
            return services.AddTmdb(configure, static _ => { });
        }

        /// <summary>Binds connection settings and consumes startup-only registration settings immediately.</summary>
        /// <param name="configuration">The application configuration; connection binding remains deferred.</param>
        /// <param name="sectionName">The connection-settings section name.</param>
        /// <param name="configureRegistration">Runs once immediately; this is not an IOptions or reload callback.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        public IServiceCollection AddTmdb(IConfiguration configuration, string sectionName,
            Action<TmdbRegistrationOptions> configureRegistration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);
            ArgumentNullException.ThrowIfNull(configureRegistration);
            return services.AddTmdb(options => configuration.GetSection(sectionName).Bind(options), configureRegistration);
        }

        /// <summary>Registers the client with explicit startup-only registration settings.</summary>
        /// <param name="configure">Configures connection settings when client options are resolved.</param>
        /// <param name="configureRegistration">Runs once immediately; its values are snapshotted before Pons services are added.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        /// <remarks>Disabling Pons resilience preserves application handlers, body deadlines, authentication,
        /// pacing and operation diagnostics. Replacement retry policies are owned by the application.</remarks>
        public IServiceCollection AddTmdb(Action<TmdbOptions> configure,
            Action<TmdbRegistrationOptions> configureRegistration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configure);
            ArgumentNullException.ThrowIfNull(configureRegistration);
            var registration = new TmdbRegistrationOptions();
            configureRegistration(registration);
            var useStandardResilience = registration.UseStandardResilience;
            if (!ClientResilienceRegistration.TryRegister(services, TmdbClient.HttpClientName, useStandardResilience))
            {
                services.Configure(configure);
                return services;
            }
            services.AddOptions<TmdbOptions>().Configure(configure).ValidateDataAnnotations().ValidateOnStart();
            services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<TmdbOptions>, TmdbOptionsValidator>());
            var client = services.AddHttpClient<TmdbClient>(TmdbClient.HttpClientName)
                .RemoveAllLoggers();
            ClientResilienceRegistration.Configure(client, useStandardResilience);
            services.TryAddTransient<ITmdbClient>(provider => provider.GetRequiredService<TmdbClient>());
            return services;
        }
    }
}
