using System.Diagnostics;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Implementation of <see cref="IWebSearchClient"/> on top of Yandex Search API.
/// </summary>
public sealed class YandexSearchClient(
    HttpClient httpClient,
    IOptions<YandexSearchOptions> options,
    IYandexSearchAuthProvider authProvider)
    : IWebSearchClient
{
    private const string SearchEndpoint = "https://searchapi.api.cloud.yandex.net/v2/web/search";
    private const string DeferredSearchEndpoint = "https://searchapi.api.cloud.yandex.net/v2/web/searchAsync";
    private const string OperationEndpoint = "https://operation.api.cloud.yandex.net/operations";

    private readonly YandexSearchOptions _options = options.Value;
    private readonly YandexSearchMetrics _metrics = new(options.Value);

    /// <inheritdoc />
    public async Task<WebSearchResult> SearchAsync(
        WebSearchRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
            return new WebSearchResult([]);

        EnsureConfigured();

        var start = Stopwatch.GetTimestamp();
        try
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, SearchEndpoint);
            message.Content = JsonContent.Create(new YandexSearchRequest(
                new YandexSearchQuery(
                    _options.SearchType,
                    request.Query),
                _options.FolderId,
                _options.ResponseFormat));

            message.Headers.Authorization = await authProvider.GetAuthorizationHeaderAsync(ct);

            using var response = await httpClient.SendAsync(message, ct);
            response.EnsureSuccessStatusCode();

            var payload = await response.Content.ReadFromJsonAsync<YandexSearchResponse>(cancellationToken: ct);
            IReadOnlyCollection<WebSearchLink> links = payload?.RawData is null
                ? []
                : ParseRawData(payload.RawData, request.Limit);

            _metrics.RecordRequest(
                YandexSearchMetrics.SearchOperation,
                true,
                Stopwatch.GetElapsedTime(start));
            _metrics.RecordLinks(YandexSearchMetrics.SearchOperation, links.Count);

            return new WebSearchResult(links);
        }
        catch (Exception exception)
        {
            _metrics.RecordRequest(
                YandexSearchMetrics.SearchOperation,
                false,
                Stopwatch.GetElapsedTime(start),
                exception);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<WebSearchOperation> SubmitOperationAsync(
        WebSearchRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
            throw new ArgumentException("Query is required.", nameof(request));

        EnsureConfigured();

        var start = Stopwatch.GetTimestamp();
        try
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, DeferredSearchEndpoint);
            message.Content = JsonContent.Create(new YandexSearchRequest(
                new YandexSearchQuery(
                    _options.SearchType,
                    request.Query),
                _options.FolderId,
                _options.ResponseFormat));
            message.Headers.Authorization = await authProvider.GetAuthorizationHeaderAsync(ct);

            using var response = await httpClient.SendAsync(message, ct);
            response.EnsureSuccessStatusCode();

            var payload = await response.Content.ReadFromJsonAsync<YandexOperationResponse>(cancellationToken: ct);
            if (string.IsNullOrWhiteSpace(payload?.Id))
                throw new InvalidOperationException("Yandex deferred search operation id was not returned.");

            _metrics.RecordRequest(
                YandexSearchMetrics.SubmitOperation,
                true,
                Stopwatch.GetElapsedTime(start));

            return new WebSearchOperation(payload.Id, WebSearchOperationStatus.Running, []);
        }
        catch (Exception exception)
        {
            _metrics.RecordRequest(
                YandexSearchMetrics.SubmitOperation,
                false,
                Stopwatch.GetElapsedTime(start),
                exception);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<WebSearchOperation> GetOperationAsync(
        string operationId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(operationId))
            throw new ArgumentException("OperationId is required.", nameof(operationId));

        EnsureConfigured();

        var start = Stopwatch.GetTimestamp();
        try
        {
            var endpoint = $"{OperationEndpoint}/{Uri.EscapeDataString(operationId)}";
            using var message = new HttpRequestMessage(HttpMethod.Get, endpoint);
            message.Headers.Authorization = await authProvider.GetAuthorizationHeaderAsync(ct);

            using var response = await httpClient.SendAsync(message, ct);
            response.EnsureSuccessStatusCode();

            var operation = ParseOperation(operationId, payload: await response.Content
                .ReadFromJsonAsync<YandexOperationResponse>(cancellationToken: ct));

            _metrics.RecordRequest(
                YandexSearchMetrics.GetOperationOperation,
                true,
                Stopwatch.GetElapsedTime(start));
            _metrics.RecordOperationResult(operation.Status);
            _metrics.RecordLinks(YandexSearchMetrics.GetOperationOperation, operation.Links.Count);

            return operation;
        }
        catch (Exception exception)
        {
            _metrics.RecordRequest(
                YandexSearchMetrics.GetOperationOperation,
                false,
                Stopwatch.GetElapsedTime(start),
                exception);
            throw;
        }
    }

    private WebSearchOperation ParseOperation(string operationId, YandexOperationResponse? payload)
    {
        if (payload is null)
            return new WebSearchOperation(
                operationId,
                WebSearchOperationStatus.Failed,
                [],
                "Yandex deferred search operation response is empty.");

        var id = payload.Id ?? operationId;

        if (!payload.Done)
            return new WebSearchOperation(id, WebSearchOperationStatus.Running, []);

        if (payload.Error is not null)
        {
            return new WebSearchOperation(
                id,
                WebSearchOperationStatus.Failed,
                [],
                payload.Error.Message ?? payload.Error.Code ?? "Yandex deferred search operation failed.");
        }

        if (string.IsNullOrWhiteSpace(payload.Response?.RawData))
        {
            return new WebSearchOperation(
                id,
                WebSearchOperationStatus.Failed,
                [],
                "Yandex deferred search operation completed without raw data.");
        }

        return new WebSearchOperation(
            id,
            WebSearchOperationStatus.Completed,
            ParseRawData(payload.Response.RawData, int.MaxValue));
    }

    private void EnsureConfigured()
    {
        if (string.IsNullOrWhiteSpace(_options.FolderId))
            throw new InvalidOperationException("Yandex Search folder id is not configured.");
    }

    private static IReadOnlyCollection<WebSearchLink> ParseRawData(string rawData, int limit)
    {
        var xml = Encoding.UTF8.GetString(Convert.FromBase64String(rawData));
        return YandexSearchResponseParser.ParseXml(xml, limit);
    }

    private sealed record YandexSearchRequest(
        [property: JsonPropertyName("query")] YandexSearchQuery Query,
        [property: JsonPropertyName("folderId")] string FolderId,
        [property: JsonPropertyName("responseFormat")] string ResponseFormat);

    private sealed record YandexSearchQuery(
        [property: JsonPropertyName("searchType")] string SearchType,
        [property: JsonPropertyName("queryText")] string QueryText);

    private sealed record YandexSearchResponse(
        [property: JsonPropertyName("rawData")] string? RawData);

    private sealed record YandexOperationResponse(
        [property: JsonPropertyName("id")] string? Id,
        [property: JsonPropertyName("done")] bool Done,
        [property: JsonPropertyName("response")] YandexSearchResponse? Response,
        [property: JsonPropertyName("error")] YandexOperationError? Error);

    private sealed record YandexOperationError(
        [property: JsonPropertyName("code")] string? Code,
        [property: JsonPropertyName("message")] string? Message);
}
