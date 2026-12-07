using System.Diagnostics.Metrics;

namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Records client metrics via <see cref="System.Diagnostics.Metrics"/>.
/// Becomes a no-op when metrics are disabled in <see cref="YandexSearchMetricsOptions"/>.
/// </summary>
internal sealed class YandexSearchMetrics
{
    /// <summary>
    /// Name of the meter used by the library. Subscribe to it via MeterListener or OpenTelemetry.
    /// </summary>
    public const string MeterName = "CoreLabs.YandexSearch.Client";

    internal const string SearchOperation = "search";
    internal const string SubmitOperation = "submit";
    internal const string GetOperationOperation = "get_operation";

    private const string Succeeded = "succeeded";
    private const string Failed = "failed";

    private static readonly Meter Meter = new(MeterName);

    private static readonly Counter<long> Requests = Meter.CreateCounter<long>(
        "yandexsearch_requests_total",
        description: "Total number of Yandex Search API requests.");

    private static readonly Histogram<double> RequestDuration = Meter.CreateHistogram<double>(
        "yandexsearch_request_duration_ms",
        unit: "ms",
        description: "Duration of Yandex Search API requests.");

    private static readonly Counter<long> OperationResults = Meter.CreateCounter<long>(
        "yandexsearch_operation_results_total",
        description: "Deferred search operation results by status.");

    private static readonly Histogram<long> ResultLinks = Meter.CreateHistogram<long>(
        "yandexsearch_links",
        description: "Number of links returned per request.");

    private static readonly Counter<long> TokenExchanges = Meter.CreateCounter<long>(
        "yandexsearch_token_exchanges_total",
        description: "IAM token exchanges for authorized key authentication.");

    private readonly bool _enabled;

    public YandexSearchMetrics(YandexSearchOptions options)
    {
        _enabled = options.Metrics.Enabled;
    }

    /// <summary>
    /// Records an API request with its duration and outcome.
    /// </summary>
    /// <param name="operation">Operation name: search, submit or get_operation.</param>
    /// <param name="succeeded">Whether the request completed without exceptions.</param>
    /// <param name="duration">Elapsed time of the request.</param>
    /// <param name="exception">Exception thrown by the request, if failed.</param>
    public void RecordRequest(string operation, bool succeeded, TimeSpan duration, Exception? exception = null)
    {
        if (!_enabled)
            return;

        var tags = Tags(
            ("operation", operation),
            ("status", succeeded ? Succeeded : Failed),
            ("exception", ExceptionName(exception)));

        Requests.Add(1, tags);
        RequestDuration.Record(duration.TotalMilliseconds, tags);
    }

    /// <summary>
    /// Records the result status of a deferred search operation poll.
    /// </summary>
    /// <param name="status">Current status of the operation.</param>
    public void RecordOperationResult(WebSearchOperationStatus status)
    {
        if (!_enabled)
            return;

        OperationResults.Add(1, Tags(("result", status.ToString().ToLowerInvariant())));
    }

    /// <summary>
    /// Records the number of links returned by a request.
    /// </summary>
    /// <param name="operation">Operation name: search or get_operation.</param>
    /// <param name="count">Number of links in the result.</param>
    public void RecordLinks(string operation, int count)
    {
        if (!_enabled)
            return;

        ResultLinks.Record(count, Tags(("operation", operation)));
    }

    /// <summary>
    /// Records an IAM token exchange attempt for authorized key authentication.
    /// </summary>
    /// <param name="succeeded">Whether the exchange completed without exceptions.</param>
    /// <param name="exception">Exception thrown by the exchange, if failed.</param>
    public void RecordTokenExchange(bool succeeded, Exception? exception = null)
    {
        if (!_enabled)
            return;

        TokenExchanges.Add(1, Tags(
            ("status", succeeded ? Succeeded : Failed),
            ("exception", ExceptionName(exception))));
    }

    private static string ExceptionName(Exception? exception)
    {
        return exception?.GetType().Name ?? "none";
    }

    private static KeyValuePair<string, object?>[] Tags(params (string Key, object? Value)[] tags)
    {
        return tags
            .Select(tag => new KeyValuePair<string, object?>(tag.Key, tag.Value))
            .ToArray();
    }
}
