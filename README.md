# CoreLabs.YandexSearch.Client

Библиотека-клиент для Yandex Search API (Web Search v2): синхронный поиск и deferred-поиск через `searchAsync` + polling операции.

Целевые платформы: `.NET 8`, `.NET 9`, `.NET 10` и `.NET 11`.

## Регистрация

```csharp
using CoreLabs.YandexSearch.Client;

// API key сервисного аккаунта
services.AddYandexSearchClient(options =>
{
    options.FolderId = "...";
    options.Auth.ApiKey = "...";
});
```

Настройки валидируются при создании опций (и на старте хоста для hosted-приложений): `FolderId` обязателен, а поля аутентификации проверяются под выбранный способ. При невалидной конфигурации выбрасывается `OptionsValidationException`.

## Способы аутентификации

Способ задаётся через `options.Auth.Type` (`YandexSearchAuthType`):

| Способ | Поля | Описание |
| --- | --- | --- |
| `ApiKey` (по умолчанию) | `ApiKey` | Статический API key, отправляется заголовком `Api-Key` |
| `IamToken` | `IamToken` | Готовый IAM-токен (`Bearer`). Не обновляется автоматически |
| `AuthorizedKey` | `ServiceAccountId`, `KeyId`, `PrivateKeyPem` | Authorized key сервисного аккаунта: IAM-токен получается через IAM API и кэшируется в памяти до истечения (с запасом 1 минута) |

`AuthorizedKey` — рекомендуемый способ для сервисов: токен получается и обновляется автоматически по JSON-ключу сервисного аккаунта (нужны `serviceAccountId`, `id` ключа и PEM приватного ключа из файла ключа).

```csharp
services.AddYandexSearchClient(options =>
{
    options.FolderId = "...";
    options.Auth.Type = YandexSearchAuthType.AuthorizedKey;
    options.Auth.ServiceAccountId = "...";
    options.Auth.KeyId = "...";
    options.Auth.PrivateKeyPem = """
        -----BEGIN RSA PRIVATE KEY-----
        ...
        -----END RSA PRIVATE KEY-----
        """;
});
```

## Метрики

Библиотека пишет метрики через `System.Diagnostics.Metrics` в meter `CoreLabs.YandexSearch.Client`. Собрать их можно через `MeterListener` или OpenTelemetry (добавив meter в `AddOpenTelemetry().WithMetrics(b => b.AddMeter("CoreLabs.YandexSearch.Client"))`).

| Инструмент | Тип | Теги | Описание |
| --- | --- | --- | --- |
| `yandexsearch_requests_total` | Counter | `operation`, `status`, `exception` | Запросы к Yandex Search API (`search`, `submit`, `get_operation`) |
| `yandexsearch_request_duration_ms` | Histogram | `operation`, `status`, `exception` | Длительность запросов к API |
| `yandexsearch_operation_results_total` | Counter | `result` | Результаты polling deferred-операций (`running`, `completed`, `failed`) |
| `yandexsearch_links` | Histogram | `operation` | Количество ссылок в ответе |
| `yandexsearch_token_exchanges_total` | Counter | `status`, `exception` | Обмены authorized key на IAM-токен |

Метрики включены по умолчанию. Отключить можно при настройке:

```csharp
services.AddYandexSearchClient(options =>
{
    options.FolderId = "...";
    options.Auth.ApiKey = "...";
    options.Metrics.Enabled = false;
});
```

## Использование

```csharp
public sealed class MyService(IWebSearchClient searchClient)
{
    public async Task DoSearch()
    {
        // Синхронный поиск
        WebSearchResult result =
            await searchClient.SearchAsync(new WebSearchRequest("запрос", Limit: 10));

        // Deferred-поиск (для тяжелых запросов)
        WebSearchOperation submitted =
            await searchClient.SubmitOperationAsync(new WebSearchRequest("запрос", Limit: 10));
        WebSearchOperation operation =
            await searchClient.GetOperationAsync(submitted.Id);

        if (operation.Status == WebSearchOperationStatus.Completed)
        {
            // operation.Links
        }
    }
}
```

## Настройки `YandexSearchOptions`

| Свойство | По умолчанию | Описание |
| --- | --- | --- |
| `FolderId` | — (обязательно) | Folder id из Yandex Cloud |
| `Auth` | `ApiKey` | Способы аутентификации, см. таблицу выше |
| `SearchType` | `SEARCH_TYPE_RU` | Тип поиска |
| `ResponseFormat` | `FORMAT_XML` | Формат ответа |

## Сборка и тесты

```bash
dotnet build CoreLabs.YandexSearch.Client.slnx
dotnet test CoreLabs.YandexSearch.Client.slnx
```
