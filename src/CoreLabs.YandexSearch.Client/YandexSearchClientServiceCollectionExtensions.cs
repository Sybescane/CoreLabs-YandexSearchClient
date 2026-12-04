using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Методы расширения для регистрации Yandex Search клиента в DI container.
/// </summary>
public static class YandexSearchClientServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует <see cref="IYandexSearchClient"/> с настройками из конфигурации.
    /// </summary>
    public static IServiceCollection AddYandexSearchClient(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<YandexSearchOptions>(configuration);
        services.AddHttpClient<IYandexSearchClient, YandexSearchClient>();

        return services;
    }

    /// <summary>
    /// Регистрирует <see cref="IYandexSearchClient"/> с настройками, заданными делегатом.
    /// </summary>
    public static IServiceCollection AddYandexSearchClient(
        this IServiceCollection services,
        Action<YandexSearchOptions> configure)
    {
        services.Configure(configure);
        services.AddHttpClient<IYandexSearchClient, YandexSearchClient>();

        return services;
    }
}
