namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// A single link returned by Yandex Search API for a search query.
/// </summary>
public sealed record YandexSearchLink
{
    /// <summary>
    /// Creates a link from the search result page.
    /// </summary>
    /// <param name="url">Absolute URL of the search result page.</param>
    /// <param name="domain">Domain reported by the search provider.</param>
    /// <param name="title">Title of the search result.</param>
    public YandexSearchLink(string url, string domain, string title = "")
    {
        Url = url;
        Domain = domain;
        Title = title;
    }

    /// <summary>
    /// Absolute URL of the search result page.
    /// </summary>
    public string Url { get; init; }

    /// <summary>
    /// Domain reported by the search provider.
    /// </summary>
    public string Domain { get; init; }

    /// <summary>
    /// Title of the search result.
    /// </summary>
    public string Title { get; init; }
}
