namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Metrics settings for the Yandex Search client.
/// </summary>
public sealed class YandexSearchMetricsOptions
{
    /// <summary>
    /// Enables recording of client metrics. Enabled by default; set to <c>false</c> to turn metrics off.
    /// </summary>
    public bool Enabled { get; set; } = true;
}
