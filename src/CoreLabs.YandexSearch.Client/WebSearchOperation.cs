namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Deferred web search operation: state and result links of an asynchronous search.
/// </summary>
/// <param name="Id">Identifier of the deferred search operation.</param>
/// <param name="Status">Current status of the operation.</param>
/// <param name="Links">Links extracted from the operation result, if completed.</param>
/// <param name="Error">Error description reported by the operation, if failed.</param>
public sealed record WebSearchOperation(
    string Id,
    WebSearchOperationStatus Status,
    IReadOnlyCollection<WebSearchLink> Links,
    string Error = "");

/// <summary>
/// States of a deferred web search operation.
/// </summary>
public enum WebSearchOperationStatus
{
    /// <summary>
    /// The operation is still running.
    /// </summary>
    Running = 0,

    /// <summary>
    /// The operation completed successfully.
    /// </summary>
    Completed = 1,

    /// <summary>
    /// The operation failed.
    /// </summary>
    Failed = 2
}
