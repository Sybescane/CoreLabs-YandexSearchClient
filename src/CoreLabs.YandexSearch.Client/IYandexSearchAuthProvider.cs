using System.Net.Http.Headers;

namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Provides the Authorization header for Yandex Search API requests.
/// </summary>
public interface IYandexSearchAuthProvider
{
    /// <summary>
    /// Returns the Authorization header for a request, obtaining or refreshing credentials when needed.
    /// Completes synchronously when the credentials are static or cached.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Authorization header value ready to be sent to Yandex Search API.</returns>
    ValueTask<AuthenticationHeaderValue> GetAuthorizationHeaderAsync(CancellationToken ct = default);
}
