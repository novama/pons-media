using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;
using Pons.Internal;
using Pons.Plex.Configuration;

namespace Pons.Plex;

/// <summary>Registers the Plex Media Server client.</summary>
public static class PlexServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        ///     Binds <see cref="PlexOptions" /> from a configuration section and registers <see cref="PlexClient" />.
        /// </summary>
        /// <param name="configuration">The configuration that has the section.</param>
        /// <param name="sectionName">The key of the section, such as <c>Plex</c>.</param>
        /// <returns>The services, for chaining.</returns>
        /// <remarks><inheritdoc cref="AddPlex(IServiceCollection, Action{PlexOptions})" path="/remarks" /></remarks>
        public IServiceCollection AddPlex(IConfiguration configuration, string sectionName)
        {
            return services.AddPlex(configuration, sectionName, static _ => { });
        }

        /// <summary>Configures <see cref="PlexOptions" /> in code and registers <see cref="PlexClient" />.</summary>
        /// <param name="configure">Sets the options: the address, the token, the client id and the product.</param>
        /// <returns>The services, for chaining.</returns>
        /// <remarks>
        ///     The options are validated when the host starts (<see cref="OptionsValidationException" /> when one is
        ///     missing). The client's <see cref="HttpClient" /> (named <see cref="PlexClient.HttpClientName" />) has the
        ///     standard resilience pipeline: transient read retries, a circuit breaker and timeouts per attempt
        ///     and in total. Mutations are not retried, including the legacy section-scan GET fallback.
        /// </remarks>
        public IServiceCollection AddPlex(Action<PlexOptions> configure)
        {
            return services.AddPlex(configure, static _ => { });
        }

        /// <summary>Binds connection settings and consumes startup-only registration settings immediately.</summary>
        /// <param name="configuration">The application configuration; connection binding remains deferred.</param>
        /// <param name="sectionName">The connection-settings section name.</param>
        /// <param name="configureRegistration">Runs once immediately; this is not an IOptions or reload callback.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        public IServiceCollection AddPlex(IConfiguration configuration, string sectionName,
            Action<PlexRegistrationOptions> configureRegistration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);
            ArgumentNullException.ThrowIfNull(configureRegistration);
            return services.AddPlex(options => configuration.GetSection(sectionName).Bind(options), configureRegistration);
        }

        /// <summary>Registers the client with explicit startup-only registration settings.</summary>
        /// <param name="configure">Configures connection settings when client options are resolved.</param>
        /// <param name="configureRegistration">Runs once immediately; its values are snapshotted before Pons services are added.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        /// <remarks>Disabling Pons resilience preserves application handlers, body deadlines, authentication,
        /// pacing and operation diagnostics. Replacement retry policies are owned by the application.</remarks>
        public IServiceCollection AddPlex(Action<PlexOptions> configure,
            Action<PlexRegistrationOptions> configureRegistration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configure);
            ArgumentNullException.ThrowIfNull(configureRegistration);
            var registration = new PlexRegistrationOptions();
            configureRegistration(registration);
            var useStandardResilience = registration.UseStandardResilience;
            if (!ClientResilienceRegistration.TryRegister(services, PlexClient.HttpClientName, useStandardResilience))
            {
                services.Configure(configure);
                return services;
            }
            services.AddOptions<PlexOptions>().Configure(configure).ValidateDataAnnotations().ValidateOnStart();
            services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<PlexOptions>, PlexOptionsValidator>());
            var client = services.AddHttpClient<PlexClient>(PlexClient.HttpClientName)
                .RemoveAllLoggers();
            ClientResilienceRegistration.Configure(client, useStandardResilience, options =>
            {
                var shouldHandle = options.Retry.ShouldHandle;
                options.Retry.ShouldHandle = arguments =>
                    arguments.Context.GetRequestMessage()?.Options.TryGetValue(
                        PlexRequestOptions.MutatesState, out var mutatesState) == true && mutatesState
                        ? ValueTask.FromResult(false)
                        : shouldHandle(arguments);
            });
            services.TryAddTransient<IPlexClient>(provider => provider.GetRequiredService<PlexClient>());
            return services;
        }
    }
}
