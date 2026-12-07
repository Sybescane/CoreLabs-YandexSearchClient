using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Default implementation of <see cref="IYandexSearchAuthProvider"/>.
/// For <see cref="YandexSearchAuthType.AuthorizedKey"/> exchanges the service account key
/// for an IAM token via the Yandex Cloud IAM API and caches it until expiration.
/// </summary>
internal sealed class YandexSearchAuthProvider(
    HttpClient httpClient,
    IOptions<YandexSearchOptions> options)
    : IYandexSearchAuthProvider
{
    private const string IamTokenEndpoint = "https://iam.api.cloud.yandex.net/iam/v1/tokens";
    private static readonly TimeSpan TokenRefreshMargin = TimeSpan.FromMinutes(1);

    private readonly YandexSearchOptions _options = options.Value;
    private readonly YandexSearchMetrics _metrics = new(options.Value);
    private readonly SemaphoreSlim _tokenLock = new(1, 1);

    private IamTokenInfo? _cachedToken;
    private RSA? _rsa;

    /// <inheritdoc />
    public ValueTask<AuthenticationHeaderValue> GetAuthorizationHeaderAsync(CancellationToken ct = default)
    {
        var auth = _options.Auth;
        switch (auth.Type)
        {
            case YandexSearchAuthType.ApiKey:
                return new ValueTask<AuthenticationHeaderValue>(
                    new AuthenticationHeaderValue("Api-Key", auth.ApiKey));
            case YandexSearchAuthType.IamToken:
                return new ValueTask<AuthenticationHeaderValue>(
                    new AuthenticationHeaderValue("Bearer", auth.IamToken));
            case YandexSearchAuthType.AuthorizedKey:
                if (IsFresh(_cachedToken))
                {
                    return new ValueTask<AuthenticationHeaderValue>(
                        new AuthenticationHeaderValue("Bearer", _cachedToken!.Token));
                }

                return new ValueTask<AuthenticationHeaderValue>(GetBearerHeaderAsync(ct));
            default:
                throw new InvalidOperationException($"Unsupported Yandex Search auth type: {auth.Type}.");
        }
    }

    private async Task<AuthenticationHeaderValue> GetBearerHeaderAsync(CancellationToken ct)
    {
        var token = await GetIamTokenAsync(ct);
        return new AuthenticationHeaderValue("Bearer", token);
    }

    private async Task<string> GetIamTokenAsync(CancellationToken ct)
    {
        if (IsFresh(_cachedToken))
            return _cachedToken!.Token;

        await _tokenLock.WaitAsync(ct);
        try
        {
            if (IsFresh(_cachedToken))
                return _cachedToken!.Token;

            _cachedToken = await ExchangeAuthorizedKeyAsync(ct);
            return _cachedToken.Token;
        }
        finally
        {
            _tokenLock.Release();
        }
    }

    private static bool IsFresh(IamTokenInfo? token)
    {
        return token is not null && token.ExpiresAt - TokenRefreshMargin > DateTimeOffset.UtcNow;
    }

    private async Task<IamTokenInfo> ExchangeAuthorizedKeyAsync(CancellationToken ct)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, IamTokenEndpoint)
            {
                Content = JsonContent.Create(new IamTokenRequest(BuildJwt()))
            };

            using var response = await httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();

            var payload = await response.Content.ReadFromJsonAsync<IamTokenResponse>(cancellationToken: ct);
            if (string.IsNullOrWhiteSpace(payload?.IamToken) || payload.ExpiresAt is null)
                throw new InvalidOperationException("Yandex IAM token response is invalid.");

            _metrics.RecordTokenExchange(true);

            return new IamTokenInfo(payload.IamToken, payload.ExpiresAt.Value);
        }
        catch (Exception exception)
        {
            _metrics.RecordTokenExchange(false, exception);
            throw;
        }
    }

    private string BuildJwt()
    {
        var auth = _options.Auth;
        _rsa ??= ImportPrivateKey(auth.PrivateKeyPem);
        var now = DateTimeOffset.UtcNow;

        var header = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(new
        {
            alg = "RS256",
            typ = "JWT",
            kid = auth.KeyId
        }));
        var payload = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(new
        {
            iss = auth.ServiceAccountId,
            aud = IamTokenEndpoint,
            iat = now.ToUnixTimeSeconds(),
            exp = now.AddHours(1).ToUnixTimeSeconds()
        }));

        var unsignedJwt = $"{header}.{payload}";
        var signature = _rsa.SignData(
            Encoding.ASCII.GetBytes(unsignedJwt),
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1);

        return $"{unsignedJwt}.{Base64UrlEncode(signature)}";
    }

    private static RSA ImportPrivateKey(string pem)
    {
        var rsa = RSA.Create();
        rsa.ImportFromPem(pem);
        return rsa;
    }

    private static string Base64UrlEncode(byte[] data)
    {
        return Convert.ToBase64String(data).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    private sealed record IamTokenRequest(
        [property: JsonPropertyName("jwt")] string Jwt);

    private sealed record IamTokenResponse(
        [property: JsonPropertyName("iamToken")] string? IamToken,
        [property: JsonPropertyName("expiresAt")] DateTimeOffset? ExpiresAt);

    private sealed record IamTokenInfo(string Token, DateTimeOffset ExpiresAt);
}
