using System.Net.Http.Headers;

namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Provides the Authorization header for Yandex Search API requests.
/// </summary>
public interface IYandexSearchAuthProvider
{
    /// <summary>
    /// Returns the Authorization header for a request, obtaining or refreshing credentials when needed.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Authorization header value ready to be sent to Yandex Search API.</returns>
    Task<AuthenticationHeaderValue> GetAuthorizationHeaderAsync(CancellationToken ct = default);
}
