namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Client for executing search queries through Yandex Search API.
/// </summary>
public interface IYandexSearchClient
{
    /// <summary>
    /// Executes a synchronous web search and returns result links.
    /// </summary>
    /// <param name="query">Search query text.</param>
    /// <param name="limit">Maximum number of links to return.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Links from the search result page.</returns>
    Task<IReadOnlyCollection<YandexSearchLink>> SearchAsync(
        string query,
        int limit,
        CancellationToken ct = default);

    /// <summary>
    /// Creates a deferred search operation in Yandex Search API.
    /// </summary>
    /// <param name="query">Search query text.</param>
    /// <param name="limit">Maximum number of links the operation should produce.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Submitted deferred search operation.</returns>
    Task<DeferredSearchSubmission> SubmitDeferredAsync(
        string query,
        int limit,
        CancellationToken ct = default);

    /// <summary>
    /// Gets the status and result of a deferred search operation.
    /// </summary>
    /// <param name="operationId">Identifier of the deferred search operation.</param>
    /// <param name="limit">Maximum number of links to return when the operation is completed.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Current status, links and error information of the operation.</returns>
    Task<DeferredSearchResult> GetDeferredResultAsync(
        string operationId,
        int limit,
        CancellationToken ct = default);
}
