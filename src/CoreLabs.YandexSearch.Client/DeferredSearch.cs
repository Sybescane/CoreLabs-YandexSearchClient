namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Результат создания deferred search operation у Yandex Search API.
/// </summary>
public sealed record DeferredSearchSubmission(string OperationId);

/// <summary>
/// Текущее состояние и ссылки, полученные из deferred search operation.
/// </summary>
public sealed record DeferredSearchResult(
    DeferredSearchResultStatus Status,
    IReadOnlyCollection<YandexSearchLink> Links,
    string Error = "");

/// <summary>
/// Перечисление состояний deferred search operation.
/// </summary>
public enum DeferredSearchResultStatus
{
    /// <summary>
    /// Операция выполняется.
    /// </summary>
    Running = 0,

    /// <summary>
    /// Операция завершена без ошибок.
    /// </summary>
    Completed = 1,

    /// <summary>
    /// Операция завершилась ошибкой.
    /// </summary>
    Failed = 2
}
