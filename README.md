# CoreLabs.YandexSearch.Client

Библиотека-клиент для Yandex Search API (Web Search v2): синхронный поиск и deferred-поиск через `searchAsync` + polling операции.

Целевые платформы: `.NET 8` и `.NET 9`.

## Регистрация

```csharp
using CoreLabs.YandexSearch.Client;

services.AddYandexSearchClient(options =>
{
    options.FolderId = "...";
    options.Auth = "..."; // Api-Key или Bearer токен
});
```

Настройки валидируются при создании опций (и на старте хоста для hosted-приложений): `FolderId` и `Auth` обязательны. При невалидной конфигурации выбрасывается `OptionsValidationException`.

## Использование

```csharp
public sealed class MyService(IYandexSearchClient searchClient)
{
    public async Task DoSearch()
    {
        // Синхронный поиск
        IReadOnlyCollection<YandexSearchLink> links =
            await searchClient.SearchAsync("запрос", limit: 10);

        // Deferred-поиск (для тяжелых запросов)
        var submission = await searchClient.SubmitDeferredAsync("запрос", limit: 10);
        var result = await searchClient.GetDeferredResultAsync(submission.OperationId, limit: 10);
    }
}
```

## Настройки `YandexSearchOptions`

| Свойство | По умолчанию | Описание |
| --- | --- | --- |
| `FolderId` | — (обязательно) | Folder id из Yandex Cloud |
| `Auth` | — (обязательно) | API key или токен |
| `AuthScheme` | `Api-Key` | Схема Authorization header |
| `SearchType` | `SEARCH_TYPE_RU` | Тип поиска |
| `ResponseFormat` | `FORMAT_XML` | Формат ответа |

## Сборка и тесты

```bash
dotnet build CoreLabs.YandexSearch.Client.slnx
dotnet test CoreLabs.YandexSearch.Client.slnx
```
