namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Client for executing web search queries through Yandex Search API.
/// </summary>
public interface IWebSearchClient
{
    /// <summary>
    /// Executes a synchronous web search and returns result links.
    /// </summary>
    /// <param name="request">Web search query parameters.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Search result with links from the search result page.</returns>
    Task<WebSearchResult> SearchAsync(
        WebSearchRequest request,
        CancellationToken ct = default);

    /// <summary>
    /// Submits a deferred search operation to Yandex Search API.
    /// </summary>
    /// <param name="request">Web search query parameters.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Submitted search operation with its identifier and current status.</returns>
    Task<WebSearchOperation> SubmitOperationAsync(
        WebSearchRequest request,
        CancellationToken ct = default);

    /// <summary>
    /// Gets the current status and result of a deferred search operation.
    /// </summary>
    /// <param name="operationId">Identifier of the deferred search operation.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Current status, links and error information of the operation.</returns>
    Task<WebSearchOperation> GetOperationAsync(
        string operationId,
        CancellationToken ct = default);
}
