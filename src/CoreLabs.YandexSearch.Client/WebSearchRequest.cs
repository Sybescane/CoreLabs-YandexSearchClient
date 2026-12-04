namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Web search query parameters.
/// </summary>
/// <param name="Query">Search query text.</param>
/// <param name="Limit">Maximum number of links to return.</param>
public sealed record WebSearchRequest(string Query, int Limit = 10);

/// <summary>
/// Result of a synchronous web search.
/// </summary>
/// <param name="Links">Links from the search result page.</param>
public sealed record WebSearchResult(IReadOnlyCollection<WebSearchLink> Links);
