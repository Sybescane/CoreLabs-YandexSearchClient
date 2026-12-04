namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Result of creating a deferred search operation in Yandex Search API.
/// </summary>
/// <param name="OperationId">Identifier of the deferred search operation.</param>
public sealed record DeferredSearchSubmission(string OperationId);

/// <summary>
/// Current state and links retrieved from a deferred search operation.
/// </summary>
/// <param name="Status">Current status of the deferred search operation.</param>
/// <param name="Links">Links extracted from the operation result, if completed.</param>
/// <param name="Error">Error description reported by the operation, if failed.</param>
public sealed record DeferredSearchResult(
    DeferredSearchResultStatus Status,
    IReadOnlyCollection<YandexSearchLink> Links,
    string Error = "");

/// <summary>
/// States of a deferred search operation.
/// </summary>
public enum DeferredSearchResultStatus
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
