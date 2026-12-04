using System.Net;
using System.Text;
using Microsoft.Extensions.Options;

namespace CoreLabs.YandexSearch.Client.UnitTests;

public sealed class YandexSearchClientDeferredTests
{
    [Fact]
    public async Task GetDeferredResultAsync_ReturnsRunningWhenOperationIsNotDone()
    {
        var handler = new StubHttpMessageHandler("{\"done\":false,\"id\":\"operation-1\"}");
        var client = CreateClient(handler);

        var result = await client.GetDeferredResultAsync("operation-1", 10);

        Assert.Equal(DeferredSearchResultStatus.Running, result.Status);
        Assert.Empty(result.Links);
        Assert.Equal(HttpMethod.Get, handler.Request!.Method);
        Assert.Equal("https://operation.api.cloud.yandex.net/operations/operation-1", handler.Request.RequestUri!.ToString());
    }

    [Fact]
    public async Task GetDeferredResultAsync_ReturnsCompletedAndParsesRawDataLinks()
    {
        var rawData = Convert.ToBase64String(Encoding.UTF8.GetBytes("""
            <?xml version="1.0" encoding="utf-8"?>
            <yandexsearch version="1.0">
              <response>
                <results>
                  <grouping>
                    <group>
                      <doc>
                        <url>https://supplier.example/a</url>
                        <domain>supplier.example</domain>
                        <title> Supplier   A </title>
                      </doc>
                    </group>
                    <group>
                      <doc>
                        <url>https://supplier.example/b</url>
                        <domain>supplier.example</domain>
                        <title>Supplier B</title>
                      </doc>
                    </group>
                  </grouping>
                </results>
              </response>
            </yandexsearch>
            """));
        var handler = new StubHttpMessageHandler(
            $"{{\"done\":true,\"response\":{{\"rawData\":\"{rawData}\"}},\"id\":\"operation-1\"}}");
        var client = CreateClient(handler);

        var result = await client.GetDeferredResultAsync("operation-1", 1);

        var link = Assert.Single(result.Links);
        Assert.Equal(DeferredSearchResultStatus.Completed, result.Status);
        Assert.Equal("https://supplier.example/a", link.Url);
        Assert.Equal("supplier.example", link.Domain);
        Assert.Equal("Supplier A", link.Title);
    }

    [Fact]
    public async Task GetDeferredResultAsync_ReturnsFailedWhenOperationContainsError()
    {
        var handler = new StubHttpMessageHandler("""
            {
              "done": true,
              "error": {
                "code": "SEARCH_FAILED",
                "message": "operation failed"
              },
              "id": "operation-1"
            }
            """);
        var client = CreateClient(handler);

        var result = await client.GetDeferredResultAsync("operation-1", 10);

        Assert.Equal(DeferredSearchResultStatus.Failed, result.Status);
        Assert.Equal("operation failed", result.Error);
        Assert.Empty(result.Links);
    }

    [Fact]
    public async Task GetDeferredResultAsync_ReturnsFailedWhenCompletedOperationHasNoRawData()
    {
        var handler = new StubHttpMessageHandler("{\"done\":true,\"response\":{},\"id\":\"operation-1\"}");
        var client = CreateClient(handler);

        var result = await client.GetDeferredResultAsync("operation-1", 10);

        Assert.Equal(DeferredSearchResultStatus.Failed, result.Status);
        Assert.Equal("Yandex deferred search operation completed without raw data.", result.Error);
    }

    private static YandexSearchClient CreateClient(HttpMessageHandler handler)
    {
        return new YandexSearchClient(
            new HttpClient(handler),
            Options.Create(new YandexSearchOptions
            {
                FolderId = "folder-1",
                Auth = "test-token"
            }));
    }

    private sealed class StubHttpMessageHandler(string responseJson) : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Request = request;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            });
        }
    }
}
