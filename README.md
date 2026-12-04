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
| `Auth` | — (обязательно) | API key или токен |
| `AuthScheme` | `Api-Key` | Схема Authorization header |
| `SearchType` | `SEARCH_TYPE_RU` | Тип поиска |
| `ResponseFormat` | `FORMAT_XML` | Формат ответа |

## Сборка и тесты

```bash
dotnet build CoreLabs.YandexSearch.Client.slnx
dotnet test CoreLabs.YandexSearch.Client.slnx
```
