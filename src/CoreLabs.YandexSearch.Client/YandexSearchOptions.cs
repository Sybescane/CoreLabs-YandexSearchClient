namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Connection settings for Yandex Search API.
/// </summary>
public sealed class YandexSearchOptions
{
    /// <summary>
    /// Yandex Cloud folder id used by Search API.
    /// </summary>
    public string FolderId { get; set; } = string.Empty;

    /// <summary>
    /// Token or API key used to authenticate against Yandex Search API.
    /// </summary>
    public string Auth { get; set; } = string.Empty;

    /// <summary>
    /// Scheme of the Authorization header sent to Yandex Search API.
    /// </summary>
    public string AuthScheme { get; set; } = "Api-Key";

    /// <summary>
    /// Search type sent to Yandex Search API.
    /// </summary>
    public string SearchType { get; set; } = "SEARCH_TYPE_RU";

    /// <summary>
    /// Response format requested from Yandex Search API.
    /// </summary>
    public string ResponseFormat { get; set; } = "FORMAT_XML";
}
