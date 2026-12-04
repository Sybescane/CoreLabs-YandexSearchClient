using System.Xml.Linq;

namespace CoreLabs.YandexSearch.Client;

/// <summary>
/// Парсер XML-выдачи Yandex Search API.
/// </summary>
internal static class YandexSearchResponseParser
{
    /// <summary>
    /// Разбирает XML поисковой выдачи и возвращает первые ссылки результата.
    /// </summary>
    public static IReadOnlyCollection<YandexSearchLink> ParseXml(string xml, int limit)
    {
        if (string.IsNullOrWhiteSpace(xml))
            return [];

        var document = XDocument.Parse(xml.TrimStart('﻿'));
        var links = new List<YandexSearchLink>();

        foreach (var doc in document.Descendants("doc"))
        {
            var url = NodeText(doc, "url");
            if (string.IsNullOrWhiteSpace(url))
                continue;

            links.Add(new YandexSearchLink(
                url,
                NodeText(doc, "domain"),
                Normalize(NodeText(doc, "title"))));

            if (links.Count >= limit)
                break;
        }

        return links;
    }

    private static string NodeText(XContainer node, string name)
    {
        return node.Element(name)?.Value.Trim() ?? string.Empty;
    }

    private static string Normalize(string value)
    {
        return string.Join(" ", value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }
}
