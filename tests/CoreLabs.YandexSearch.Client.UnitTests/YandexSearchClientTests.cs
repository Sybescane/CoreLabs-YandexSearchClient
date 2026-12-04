using System.Net;
using System.Text;
using Microsoft.Extensions.Options;

namespace CoreLabs.YandexSearch.Client.UnitTests;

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

        var links = await client.SearchAsync("query", 10);

        var link = Assert.Single(links);
        Assert.Equal("https://supplier.example/a", link.Url);
        Assert.Equal(HttpMethod.Post, handler.Request!.Method);
        Assert.Equal("https://searchapi.api.cloud.yandex.net/v2/web/search", handler.Request.RequestUri!.ToString());
        Assert.Equal("Api-Key", handler.Request.Headers.Authorization!.Scheme);
        Assert.Equal("test-token", handler.Request.Headers.Authorization.Parameter);
    }

    [Fact]
    public async Task SearchAsync_ReturnsEmptyForBlankQueryWithoutCallingApi()
    {
        var handler = new StubHttpMessageHandler("{}");
        var client = CreateClient(handler);

        var links = await client.SearchAsync(" ", 10);

        Assert.Empty(links);
        Assert.Null(handler.Request);
    }

    [Fact]
    public async Task SearchAsync_ThrowsWhenFolderIdIsNotConfigured()
    {
        var handler = new StubHttpMessageHandler("{}");
        var client = new YandexSearchClient(
            new HttpClient(handler),
            Options.Create(new YandexSearchOptions { Auth = "test-token" }));

        await Assert.ThrowsAsync<InvalidOperationException>(() => client.SearchAsync("query", 10));
    }

    [Fact]
    public async Task SubmitDeferredAsync_ReturnsOperationId()
    {
        var handler = new StubHttpMessageHandler("{\"done\":false,\"id\":\"operation-42\"}");
        var client = CreateClient(handler);

        var submission = await client.SubmitDeferredAsync("query", 10);

        Assert.Equal("operation-42", submission.OperationId);
        Assert.Equal("https://searchapi.api.cloud.yandex.net/v2/web/searchAsync", handler.Request!.RequestUri!.ToString());
    }

    [Fact]
    public async Task SubmitDeferredAsync_ThrowsWhenOperationIdIsMissing()
    {
        var handler = new StubHttpMessageHandler("{\"done\":false}");
        var client = CreateClient(handler);

        await Assert.ThrowsAsync<InvalidOperationException>(() => client.SubmitDeferredAsync("query", 10));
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
