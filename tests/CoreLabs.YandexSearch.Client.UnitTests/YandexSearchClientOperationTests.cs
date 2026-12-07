using System.Net;
using System.Text;
using Microsoft.Extensions.Options;

namespace CoreLabs.YandexSearch.Client.UnitTests;

[Collection("Metrics tests")]
public sealed class YandexSearchClientOperationTests
{
    [Fact]
    public async Task GetOperationAsync_ReturnsRunningWhenOperationIsNotDone()
    {
        var handler = new StubHttpMessageHandler("{\"done\":false,\"id\":\"operation-1\"}");
        var client = CreateClient(handler);

        var operation = await client.GetOperationAsync("operation-1");

        Assert.Equal(WebSearchOperationStatus.Running, operation.Status);
        Assert.Equal("operation-1", operation.Id);
        Assert.Empty(operation.Links);
        Assert.Equal(HttpMethod.Get, handler.Request!.Method);
        Assert.Equal("https://operation.api.cloud.yandex.net/operations/operation-1", handler.Request.RequestUri!.ToString());
    }

    [Fact]
    public async Task GetOperationAsync_ReturnsCompletedAndParsesRawDataLinks()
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

        var operation = await client.GetOperationAsync("operation-1");

        Assert.Equal(WebSearchOperationStatus.Completed, operation.Status);
        Assert.Equal(2, operation.Links.Count);
        var link = operation.Links.First();
        Assert.Equal("https://supplier.example/a", link.Url);
        Assert.Equal("supplier.example", link.Domain);
        Assert.Equal("Supplier A", link.Title);
    }

    [Fact]
    public async Task GetOperationAsync_ReturnsFailedWhenOperationContainsError()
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

        var operation = await client.GetOperationAsync("operation-1");

        Assert.Equal(WebSearchOperationStatus.Failed, operation.Status);
        Assert.Equal("operation failed", operation.Error);
        Assert.Empty(operation.Links);
    }

    [Fact]
    public async Task GetOperationAsync_ReturnsFailedWhenCompletedOperationHasNoRawData()
    {
        var handler = new StubHttpMessageHandler("{\"done\":true,\"response\":{},\"id\":\"operation-1\"}");
        var client = CreateClient(handler);

        var operation = await client.GetOperationAsync("operation-1");

        Assert.Equal(WebSearchOperationStatus.Failed, operation.Status);
        Assert.Equal("Yandex deferred search operation completed without raw data.", operation.Error);
    }

    private static YandexSearchClient CreateClient(HttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler);
        var options = Options.Create(new YandexSearchOptions
        {
            FolderId = "folder-1",
            Auth = new YandexSearchAuthOptions { ApiKey = "test-key" }
        });

        return new YandexSearchClient(
            httpClient,
            options,
            new YandexSearchAuthProvider(httpClient, options));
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
