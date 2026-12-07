using System.Net;
using System.Text;
using Microsoft.Extensions.Options;

namespace CoreLabs.YandexSearch.Client.UnitTests;

[Collection("Metrics tests")]
public sealed class YandexSearchClientTests
{
    [Fact]
    public async Task SearchAsync_PostsSearchRequestAndParsesLinks()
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
                        <title>Supplier A</title>
                      </doc>
                    </group>
                  </grouping>
                </results>
              </response>
            </yandexsearch>
            """));
        var handler = new StubHttpMessageHandler($"{{\"rawData\":\"{rawData}\"}}");
        var client = CreateClient(handler);

        var result = await client.SearchAsync(new WebSearchRequest("query"));

        var link = Assert.Single(result.Links);
        Assert.Equal("https://supplier.example/a", link.Url);
        Assert.Equal(HttpMethod.Post, handler.Request!.Method);
        Assert.Equal("https://searchapi.api.cloud.yandex.net/v2/web/search", handler.Request.RequestUri!.ToString());
        Assert.Equal("Api-Key", handler.Request.Headers.Authorization!.Scheme);
        Assert.Equal("test-key", handler.Request.Headers.Authorization.Parameter);
    }

    [Fact]
    public async Task SearchAsync_AppliesRequestLimit()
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
                        <title>Supplier A</title>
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
        var handler = new StubHttpMessageHandler($"{{\"rawData\":\"{rawData}\"}}");
        var client = CreateClient(handler);

        var result = await client.SearchAsync(new WebSearchRequest("query", Limit: 1));

        Assert.Single(result.Links);
    }

    [Fact]
    public async Task SearchAsync_ReturnsEmptyForBlankQueryWithoutCallingApi()
    {
        var handler = new StubHttpMessageHandler("{}");
        var client = CreateClient(handler);

        var result = await client.SearchAsync(new WebSearchRequest(" "));

        Assert.Empty(result.Links);
        Assert.Null(handler.Request);
    }

    [Fact]
    public async Task SearchAsync_ThrowsWhenFolderIdIsNotConfigured()
    {
        var handler = new StubHttpMessageHandler("{}");
        var options = Options.Create(new YandexSearchOptions
        {
            Auth = new YandexSearchAuthOptions { ApiKey = "test-key" }
        });
        var client = new YandexSearchClient(
            new HttpClient(handler),
            options,
            new YandexSearchAuthProvider(new HttpClient(handler), options));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.SearchAsync(new WebSearchRequest("query")));
    }

    [Fact]
    public async Task SubmitOperationAsync_ReturnsRunningOperation()
    {
        var handler = new StubHttpMessageHandler("{\"done\":false,\"id\":\"operation-42\"}");
        var client = CreateClient(handler);

        var operation = await client.SubmitOperationAsync(new WebSearchRequest("query"));

        Assert.Equal("operation-42", operation.Id);
        Assert.Equal(WebSearchOperationStatus.Running, operation.Status);
        Assert.Equal("https://searchapi.api.cloud.yandex.net/v2/web/searchAsync", handler.Request!.RequestUri!.ToString());
    }

    [Fact]
    public async Task SubmitOperationAsync_ThrowsWhenOperationIdIsMissing()
    {
        var handler = new StubHttpMessageHandler("{\"done\":false}");
        var client = CreateClient(handler);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.SubmitOperationAsync(new WebSearchRequest("query")));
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
