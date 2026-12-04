namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Настройки подключения к Yandex Search API.
/// </summary>
public sealed class YandexSearchOptions
{
    /// <summary>
    /// Yandex Cloud folder id для Search API.
    /// </summary>
    public string FolderId { get; set; } = string.Empty;

    /// <summary>
    /// Токен или API key для Yandex Search API.
    /// </summary>
    public string Auth { get; set; } = string.Empty;

    /// <summary>
    /// Схема Authorization header для Yandex Search API.
    /// </summary>
    public string AuthScheme { get; set; } = "Api-Key";

    /// <summary>
    /// Тип поиска, отправляемый в Yandex Search API.
    /// </summary>
    public string SearchType { get; set; } = "SEARCH_TYPE_RU";

    /// <summary>
    /// Формат ответа Yandex Search API.
    /// </summary>
    public string ResponseFormat { get; set; } = "FORMAT_XML";
}
