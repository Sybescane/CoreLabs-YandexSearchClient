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
    /// Authentication settings for Yandex Search API.
    /// </summary>
    public YandexSearchAuthOptions Auth { get; set; } = new();

    /// <summary>
    /// Metrics settings for the client.
    /// </summary>
    public YandexSearchMetricsOptions Metrics { get; set; } = new();

    /// <summary>
    /// Search type sent to Yandex Search API.
    /// </summary>
    public string SearchType { get; set; } = "SEARCH_TYPE_RU";

    /// <summary>
    /// Response format requested from Yandex Search API.
    /// </summary>
    public string ResponseFormat { get; set; } = "FORMAT_XML";
}
