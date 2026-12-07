using System.Diagnostics.Metrics;
using System.Net;
using System.Text;
using Microsoft.Extensions.Options;

namespace CoreLabs.YandexSearch.Client.UnitTests;

[CollectionDefinition("Metrics tests", DisableParallelization = true)]
public sealed class MetricsTestCollection;

[Collection("Metrics tests")]
public sealed class YandexSearchMetricsTests
{
    private static readonly string ResponseJson = CreateResponseJson();

    [Fact]
    public async Task SearchAsync_RecordsRequestMetricsWhenEnabled()
    {
        var measurements = new List<(string Instrument, double Value)>();
        using var listener = CreateListener(measurements);
        var client = CreateClient(enabled: true);

        await client.SearchAsync(new WebSearchRequest("query"));

        Assert.Contains(measurements, m => m.Instrument == "yandexsearch_requests_total");
        Assert.Contains(measurements, m => m.Instrument == "yandexsearch_request_duration_ms");
        Assert.Contains(measurements, m => m.Instrument == "yandexsearch_links");
    }

    [Fact]
    public async Task SearchAsync_DoesNotRecordMetricsWhenDisabled()
    {
        var measurements = new List<(string Instrument, double Value)>();
        using var listener = CreateListener(measurements);
        var client = CreateClient(enabled: false);

        await client.SearchAsync(new WebSearchRequest("query"));

        Assert.Empty(measurements);
    }

    private static MeterListener CreateListener(List<(string Instrument, double Value)> measurements)
    {
        var listener = new MeterListener
        {
            InstrumentPublished = (instrument, l) =>
            {
                if (instrument.Meter.Name == YandexSearchMetrics.MeterName)
                    l.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<long>(
            (instrument, value, _, _) => measurements.Add((instrument.Name, value)));
        listener.SetMeasurementEventCallback<double>(
            (instrument, value, _, _) => measurements.Add((instrument.Name, value)));
        listener.Start();

        return listener;
    }

    private static YandexSearchClient CreateClient(bool enabled)
    {
        var handler = new StubHttpMessageHandler(ResponseJson);
        var httpClient = new HttpClient(handler);
        var options = Options.Create(new YandexSearchOptions
        {
            FolderId = "folder-1",
            Auth = new YandexSearchAuthOptions { ApiKey = "test-key" },
            Metrics = new YandexSearchMetricsOptions { Enabled = enabled }
        });

        return new YandexSearchClient(
            httpClient,
            options,
            new YandexSearchAuthProvider(httpClient, options));
    }

    private static string CreateResponseJson()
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

        return $"{{\"rawData\":\"{rawData}\"}}";
    }

    private sealed class StubHttpMessageHandler(string responseJson) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            });
        }
    }
}
