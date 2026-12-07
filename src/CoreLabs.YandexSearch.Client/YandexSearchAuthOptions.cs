namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Authentication settings for Yandex Search API.
/// </summary>
public sealed class YandexSearchAuthOptions
{
    /// <summary>
    /// Authentication method used by the client.
    /// </summary>
    public YandexSearchAuthType Type { get; set; } = YandexSearchAuthType.ApiKey;

    /// <summary>
    /// API key of the service account. Used when <see cref="Type"/> is <see cref="YandexSearchAuthType.ApiKey"/>.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Ready-to-use IAM token. Used when <see cref="Type"/> is <see cref="YandexSearchAuthType.IamToken"/>.
    /// The token is not refreshed automatically; use <see cref="YandexSearchAuthType.AuthorizedKey"/> instead.
    /// </summary>
    public string IamToken { get; set; } = string.Empty;

    /// <summary>
    /// Service account id. Used when <see cref="Type"/> is <see cref="YandexSearchAuthType.AuthorizedKey"/>.
    /// </summary>
    public string ServiceAccountId { get; set; } = string.Empty;

    /// <summary>
    /// Id of the authorized key issued for the service account.
    /// Used when <see cref="Type"/> is <see cref="YandexSearchAuthType.AuthorizedKey"/>.
    /// </summary>
    public string KeyId { get; set; } = string.Empty;

    /// <summary>
    /// PEM-encoded RSA private key of the authorized key.
    /// Used when <see cref="Type"/> is <see cref="YandexSearchAuthType.AuthorizedKey"/>.
    /// </summary>
    public string PrivateKeyPem { get; set; } = string.Empty;
}

/// <summary>
/// Authentication methods supported by Yandex Search API.
/// </summary>
public enum YandexSearchAuthType
{
    /// <summary>
    /// Static API key sent as the <c>Api-Key</c> header.
    /// </summary>
    ApiKey = 0,

    /// <summary>
    /// Ready-to-use IAM token sent as the <c>Bearer</c> header. Not refreshed automatically.
    /// </summary>
    IamToken = 1,

    /// <summary>
    /// Authorized key of a service account. An IAM token is obtained via the Yandex Cloud IAM API
    /// and cached in memory until expiration.
    /// </summary>
    AuthorizedKey = 2
}
