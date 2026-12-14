using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Options;
using Pons.Internal;
using Pons.OpenSubtitles.Configuration;
using Pons.OpenSubtitles.Http;

namespace Pons.OpenSubtitles;

/// <summary>Registers the OpenSubtitles client.</summary>
public static class OpenSubtitlesServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        ///     Binds <see cref="OpenSubtitlesOptions" /> from a configuration section and registers
        ///     <see cref="OpenSubtitlesClient" />.
        /// </summary>
        /// <param name="configuration">The configuration that has the section.</param>
        /// <param name="sectionName">The key of the section, such as <c>OpenSubtitles</c>.</param>
        /// <returns>The services, for chaining.</returns>
        /// <remarks><inheritdoc cref="AddOpenSubtitles(IServiceCollection, Action{OpenSubtitlesOptions})" path="/remarks" /></remarks>
        public IServiceCollection AddOpenSubtitles(IConfiguration configuration, string sectionName)
        {
            return services.AddOpenSubtitles(configuration, sectionName, static _ => { });
        }

        /// <summary>
        ///     Configures <see cref="OpenSubtitlesOptions" /> in code and registers <see cref="OpenSubtitlesClient" />.
        /// </summary>
        /// <param name="configure">
        ///     Sets the options, at least <see cref="OpenSubtitlesOptions.ApiKey" /> and
        ///     <see cref="OpenSubtitlesOptions.UserAgent" />.
        /// </param>
        /// <returns>The services, for chaining.</returns>
        /// <remarks>
        ///     The options are validated when the host starts (<see cref="OptionsValidationException" /> without an
        ///     API key or a user agent). One client is registered for the whole application, since it keeps the
        ///     session and paces the requests. Its <see cref="HttpClient" /> has the standard resilience pipeline:
        ///     retries with backoff for 5xx, 429 (after <c>Retry-After</c>) and timeouts, never for POST, so a login
        ///     or a download is not sent twice.
        /// </remarks>
        public IServiceCollection AddOpenSubtitles(Action<OpenSubtitlesOptions> configure)
        {
            return services.AddOpenSubtitles(configure, static _ => { });
        }

        /// <summary>Binds connection settings and consumes startup-only registration settings immediately.</summary>
        /// <param name="configuration">The application configuration; connection binding remains deferred.</param>
        /// <param name="sectionName">The connection-settings section name.</param>
        /// <param name="configureRegistration">Runs once immediately; this is not an IOptions or reload callback.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        public IServiceCollection AddOpenSubtitles(IConfiguration configuration, string sectionName,
            Action<OpenSubtitlesRegistrationOptions> configureRegistration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);
            ArgumentNullException.ThrowIfNull(configureRegistration);
            return services.AddOpenSubtitles(options => configuration.GetSection(sectionName).Bind(options), configureRegistration);
        }

        /// <summary>Registers the client with explicit startup-only registration settings.</summary>
        /// <param name="configure">Configures connection settings when client options are resolved.</param>
        /// <param name="configureRegistration">Runs once immediately; its values are snapshotted before Pons services are added.</param>
        /// <returns>The service collection.</returns>
        /// <exception cref="InvalidOperationException">An earlier registration selected different resilience settings.</exception>
        /// <remarks>Disabling Pons resilience preserves application handlers, body deadlines, authentication,
        /// pacing and operation diagnostics. Replacement retry policies are owned by the application.</remarks>
        public IServiceCollection AddOpenSubtitles(Action<OpenSubtitlesOptions> configure,
            Action<OpenSubtitlesRegistrationOptions> configureRegistration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configure);
            ArgumentNullException.ThrowIfNull(configureRegistration);
            var registration = new OpenSubtitlesRegistrationOptions();
            configureRegistration(registration);
            var useStandardResilience = registration.UseStandardResilience;
            if (!ClientResilienceRegistration.TryRegister(services, OpenSubtitlesClient.HttpClientName, useStandardResilience))
            {
                services.Configure(configure);
                return services;
            }
            services.AddOptions<OpenSubtitlesOptions>().Configure(configure).ValidateDataAnnotations().ValidateOnStart();
            services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<OpenSubtitlesOptions>, OpenSubtitlesOptionsValidator>());
            services.TryAddSingleton(TimeProvider.System);
            services.TryAddSingleton(provider => new RequestPacer(provider.GetRequiredService<TimeProvider>(),
                provider.GetRequiredService<IOptions<OpenSubtitlesOptions>>().Value.MinRequestInterval));
            services.TryAddTransient<RequestPacingHandler>();
            // Each request would otherwise log four lines at Information; failures and retries still log.
            var client = services.AddHttpClient(OpenSubtitlesClient.HttpClientName)
                .RemoveAllLoggers()
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
            ClientResilienceRegistration.Configure(client, useStandardResilience);
            // Inner handlers run once per attempt; an outer pacer would miss retries.
            client.AddHttpMessageHandler<RequestPacingHandler>();
            services.PostConfigure<HttpClientFactoryOptions>(OpenSubtitlesClient.HttpClientName, options => options.HttpMessageHandlerBuilderActions.Add(builder =>
            {
                // Consumers may append a replacement retry pipeline after registration.
                foreach (var pacing in builder.AdditionalHandlers.OfType<RequestPacingHandler>().ToArray())
                {
                    builder.AdditionalHandlers.Remove(pacing);
                    builder.AdditionalHandlers.Add(pacing);
                }
            }));
            services.TryAddSingleton<OpenSubtitlesClient>();
            services.TryAddSingleton<IOpenSubtitlesClient>(provider => provider.GetRequiredService<OpenSubtitlesClient>());
            return services;
        }
    }
}
