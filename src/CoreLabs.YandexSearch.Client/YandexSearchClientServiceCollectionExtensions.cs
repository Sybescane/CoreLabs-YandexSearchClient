using Microsoft.Extensions.DependencyInjection;

namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Extension methods for registering the Yandex Search client in the DI container.
/// </summary>
public static class YandexSearchClientServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IWebSearchClient"/> with the settings provided by the delegate.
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
                options => IsAuthConfigured(options.Auth),
                "Yandex Search auth is not configured for the selected auth type.")
            .ValidateOnStart();

        services.AddHttpClient<IYandexSearchAuthProvider, YandexSearchAuthProvider>();
        services.AddHttpClient<IWebSearchClient, YandexSearchClient>();

        return services;
    }

    private static bool IsAuthConfigured(YandexSearchAuthOptions auth)
    {
        return auth.Type switch
        {
            YandexSearchAuthType.ApiKey => !string.IsNullOrWhiteSpace(auth.ApiKey),
            YandexSearchAuthType.IamToken => !string.IsNullOrWhiteSpace(auth.IamToken),
            YandexSearchAuthType.AuthorizedKey =>
                !string.IsNullOrWhiteSpace(auth.ServiceAccountId) &&
                !string.IsNullOrWhiteSpace(auth.KeyId) &&
                !string.IsNullOrWhiteSpace(auth.PrivateKeyPem),
            _ => false
        };
    }
}
