using System;
using System.Net.Http;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EncompassRest.DependencyInjection
{
    /// <summary>
    /// Registers EncompassRest with <see cref="IHttpClientFactory"/>, options, and logging.
    /// </summary>
    public static class EncompassRestServiceCollectionExtensions
    {
        /// <summary>
        /// Registers <see cref="IEncompassRestClient"/>, <see cref="IEncompassRestClientFactory"/>, and the named Encompass HTTP clients.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <param name="configure">Configures <see cref="EncompassRestOptions"/>.</param>
        /// <returns>The API client builder so callers can add handlers or policies.</returns>
        public static IHttpClientBuilder AddEncompassRest(this IServiceCollection services, Action<EncompassRestOptions> configure)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }
            if (configure == null)
            {
                throw new ArgumentNullException(nameof(configure));
            }

            services.AddOptions<EncompassRestOptions>().Configure(configure);
            return services.AddEncompassRestCore();
        }

        /// <summary>
        /// Binds <see cref="EncompassRestOptions"/> from <paramref name="configuration"/>.
        /// Pass the EncompassRest section (<c>configuration.GetSection(EncompassRestOptions.DefaultSectionName)</c>) or use the overload that takes a section name.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <param name="configuration">The configuration section that contains the options.</param>
        /// <returns></returns>
        public static IHttpClientBuilder AddEncompassRest(this IServiceCollection services, IConfiguration configuration)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            services.Configure<EncompassRestOptions>(configuration);
            return services.AddEncompassRestCore();
        }

        /// <summary>
        /// Binds <see cref="EncompassRestOptions"/> from <paramref name="sectionName"/>.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <param name="configuration">Application configuration.</param>
        /// <param name="sectionName">Configuration section name.</param>
        /// <returns></returns>
        public static IHttpClientBuilder AddEncompassRest(this IServiceCollection services, IConfiguration configuration, string sectionName)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }
            if (string.IsNullOrEmpty(sectionName))
            {
                throw new ArgumentNullException(nameof(sectionName));
            }

            services.Configure<EncompassRestOptions>(configuration.GetSection(sectionName));
            return services.AddEncompassRestCore();
        }

        private static IHttpClientBuilder AddEncompassRestCore(this IServiceCollection services)
        {
            services.AddSingleton<EncompassRestSession>();
            services.AddTransient<EncompassRestDelegatingHandler>();
            services.AddSingleton<EncompassRestClientFactory>();
            services.AddSingleton<IEncompassRestClientFactory>(static serviceProvider => serviceProvider.GetRequiredService<EncompassRestClientFactory>());
            services.AddSingleton<EncompassRestClientProvider>();
            services.AddSingleton<IEncompassRestClientProvider>(static serviceProvider => serviceProvider.GetRequiredService<EncompassRestClientProvider>());
            services.AddSingleton<IEncompassRestClient>(static serviceProvider => serviceProvider.GetRequiredService<EncompassRestClientProvider>());

            services.AddHttpClient(EncompassRestOptions.TokenHttpClientName, ConfigureTokenClient)
                .ConfigurePrimaryHttpMessageHandler(CreatePrimaryHandler);

            return services.AddHttpClient(EncompassRestOptions.HttpClientName, ConfigureApiClient)
                .ConfigurePrimaryHttpMessageHandler(CreatePrimaryHandler)
                .AddHttpMessageHandler<EncompassRestDelegatingHandler>();
        }

        private static void ConfigureApiClient(IServiceProvider serviceProvider, HttpClient client)
        {
            var options = serviceProvider.GetRequiredService<IOptions<EncompassRestOptions>>().Value;
            ApplyCommon(client, options);
        }

        private static void ConfigureTokenClient(IServiceProvider serviceProvider, HttpClient client)
        {
            var options = serviceProvider.GetRequiredService<IOptions<EncompassRestOptions>>().Value;
            ApplyCommon(client, options);
            if (!string.IsNullOrEmpty(options.ApiClientId))
            {
                var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{options.ApiClientId}:{options.ApiClientSecret.Replace("%", "%25")}"));
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
            }
        }

        private static void ApplyCommon(HttpClient client, EncompassRestOptions options)
        {
            var baseAddress = string.IsNullOrWhiteSpace(options.BaseAddress) ? "https://api.elliemae.com/" : options.BaseAddress;
            if (!baseAddress.EndsWith("/", StringComparison.Ordinal))
            {
                baseAddress += "/";
            }
            client.BaseAddress = new Uri(baseAddress);
            client.Timeout = options.Timeout > TimeSpan.Zero ? options.Timeout : TimeSpan.FromSeconds(100);
        }

        private static HttpMessageHandler CreatePrimaryHandler()
        {
#if NET8_0_OR_GREATER
            return new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(2)
            };
#else
            return new HttpClientHandler();
#endif
        }
    }
}
