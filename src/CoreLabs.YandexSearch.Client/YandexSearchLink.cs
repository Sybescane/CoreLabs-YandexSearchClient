namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Представляет одну ссылку, возвращенную Yandex Search API по поисковому запросу.
/// </summary>
public sealed record YandexSearchLink
{
    /// <summary>
    /// Создает ссылку из поисковой выдачи.
    /// </summary>
    public YandexSearchLink(string url, string domain, string title = "")
    {
        Url = url;
        Domain = domain;
        Title = title;
    }

    /// <summary>
    /// Абсолютный URL страницы из поисковой выдачи.
    /// </summary>
    public string Url { get; init; }

    /// <summary>
    /// Домен, полученный от поискового провайдера.
    /// </summary>
    public string Domain { get; init; }

    /// <summary>
    /// Заголовок результата поиска.
    /// </summary>
    public string Title { get; init; }
}
