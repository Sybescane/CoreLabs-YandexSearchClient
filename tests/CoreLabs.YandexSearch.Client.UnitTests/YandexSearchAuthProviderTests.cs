using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace CoreLabs.YandexSearch.Client.UnitTests;

[Collection("Metrics tests")]
public sealed class YandexSearchAuthProviderTests
{
    [Fact]
    public async Task GetAuthorizationHeaderAsync_ReturnsApiKeyHeader()
    {
        var provider = CreateProvider(
            new StubHttpMessageHandler("{}"),
            new YandexSearchAuthOptions { ApiKey = "test-key" });

        var header = await provider.GetAuthorizationHeaderAsync();

        Assert.Equal("Api-Key", header.Scheme);
        Assert.Equal("test-key", header.Parameter);
    }

    [Fact]
    public async Task GetAuthorizationHeaderAsync_ReturnsBearerHeaderForIamToken()
    {
        var provider = CreateProvider(
            new StubHttpMessageHandler("{}"),
            new YandexSearchAuthOptions
            {
                Type = YandexSearchAuthType.IamToken,
                IamToken = "iam-token-1"
            });

        var header = await provider.GetAuthorizationHeaderAsync();

        Assert.Equal("Bearer", header.Scheme);
        Assert.Equal("iam-token-1", header.Parameter);
    }

    [Fact]
    public async Task GetAuthorizationHeaderAsync_ExchangesAuthorizedKeyAndCachesToken()
    {
        using var rsa = RSA.Create(2048);
        var handler = new StubHttpMessageHandler($$"""
            {
              "iamToken": "iam-token-1",
              "expiresAt": "{{DateTimeOffset.UtcNow.AddHours(2):O}}"
            }
            """);
        var provider = CreateProvider(
            handler,
            new YandexSearchAuthOptions
            {
                Type = YandexSearchAuthType.AuthorizedKey,
                ServiceAccountId = "sa-1",
                KeyId = "key-1",
                PrivateKeyPem = CreatePrivateKeyPem(rsa)
            });

        var first = await provider.GetAuthorizationHeaderAsync();
        var second = await provider.GetAuthorizationHeaderAsync();

        Assert.Equal("Bearer", first.Scheme);
        Assert.Equal("iam-token-1", first.Parameter);
        Assert.Equal("iam-token-1", second.Parameter);
        Assert.Equal(1, handler.RequestCount);
    }

    [Fact]
    public async Task GetAuthorizationHeaderAsync_SendsValidSignedJwtForAuthorizedKey()
    {
        using var rsa = RSA.Create(2048);
        var handler = new StubHttpMessageHandler($$"""
            {
              "iamToken": "iam-token-1",
              "expiresAt": "{{DateTimeOffset.UtcNow.AddHours(2):O}}"
            }
            """);
        var provider = CreateProvider(
            handler,
            new YandexSearchAuthOptions
            {
                Type = YandexSearchAuthType.AuthorizedKey,
                ServiceAccountId = "sa-1",
                KeyId = "key-1",
                PrivateKeyPem = CreatePrivateKeyPem(rsa)
            });

        await provider.GetAuthorizationHeaderAsync();

        var requestBody = handler.RequestBody!;
        var jwt = JsonDocument.Parse(requestBody).RootElement.GetProperty("jwt").GetString()!;
        var parts = jwt.Split('.');
        Assert.Equal(3, parts.Length);

        var header = Decode(parts[0]);
        Assert.Equal("RS256", header.RootElement.GetProperty("alg").GetString());
        Assert.Equal("key-1", header.RootElement.GetProperty("kid").GetString());

        var payload = Decode(parts[1]);
        Assert.Equal("sa-1", payload.RootElement.GetProperty("iss").GetString());
        Assert.Equal("https://iam.api.cloud.yandex.net/iam/v1/tokens", payload.RootElement.GetProperty("aud").GetString());

        using var publicKey = RSA.Create();
        publicKey.ImportRSAPublicKey(rsa.ExportRSAPublicKey(), out _);
        Assert.True(publicKey.VerifyData(
            Encoding.ASCII.GetBytes($"{parts[0]}.{parts[1]}"),
            Base64UrlDecode(parts[2]),
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1));
    }

    private static YandexSearchAuthProvider CreateProvider(
        HttpMessageHandler handler,
        YandexSearchAuthOptions auth)
    {
        var options = Options.Create(new YandexSearchOptions
        {
            FolderId = "folder-1",
            Auth = auth
        });

        return new YandexSearchAuthProvider(new HttpClient(handler), options);
    }

    private static string CreatePrivateKeyPem(RSA rsa)
    {
        return $"-----BEGIN RSA PRIVATE KEY-----\n{Convert.ToBase64String(rsa.ExportRSAPrivateKey())}\n-----END RSA PRIVATE KEY-----\n";
    }

    private static JsonDocument Decode(string base64UrlPart)
    {
        return JsonDocument.Parse(Base64UrlDecode(base64UrlPart));
    }

    private static byte[] Base64UrlDecode(string base64Url)
    {
        var base64 = base64Url.Replace('-', '+').Replace('_', '/');
        base64 += new string('=', (4 - base64.Length % 4) % 4);
        return Convert.FromBase64String(base64);
    }

    private sealed class StubHttpMessageHandler(string responseJson) : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }
        public string? RequestBody { get; private set; }
        public int RequestCount { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Request = request;
            RequestBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            RequestCount++;

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            };
        }
    }
}
