using Microsoft.Extensions.DependencyInjection;

namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Extension methods for registering the Yandex Search client in the DI container.
/// </summary>
public static class YandexSearchClientServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IYandexSearchClient"/> with the settings provided by the delegate.
    /// Options are validated when the options are created and, for hosted applications, on startup.
    /// </summary>
    /// <param name="services">Service collection to register the client in.</param>
    /// <param name="configure">Delegate that configures <see cref="YandexSearchOptions"/>.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddYandexSearchClient(
        this IServiceCollection services,
        Action<YandexSearchOptions> configure)
    {
        services
            .AddOptions<YandexSearchOptions>()
            .Configure(configure)
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.FolderId),
                "Yandex Search folder id is not configured.")
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Auth),
                "Yandex Search auth is not configured.")
            .ValidateOnStart();

        services.AddHttpClient<IYandexSearchClient, YandexSearchClient>();

        return services;
    }
}
