namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Клиент для выполнения поисковых запросов через Yandex Search API.
/// </summary>
public interface IYandexSearchClient
{
    /// <summary>
    /// Выполняет синхронный web search и возвращает ссылки выдачи.
    /// </summary>
    Task<IReadOnlyCollection<YandexSearchLink>> SearchAsync(
        string query,
        int limit,
        CancellationToken ct = default);

    /// <summary>
    /// Создает deferred search operation в Yandex Search API.
    /// </summary>
    Task<DeferredSearchSubmission> SubmitDeferredAsync(
        string query,
        int limit,
        CancellationToken ct = default);

    /// <summary>
    /// Получает статус и результат deferred search operation.
    /// </summary>
    Task<DeferredSearchResult> GetDeferredResultAsync(
        string operationId,
        int limit,
        CancellationToken ct = default);
}
