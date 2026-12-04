namespace CoreLabs.YandexSearch.Client.UnitTests;

public sealed class YandexSearchResponseParserTests
{
    [Fact]
    public void ParseXml_ReturnsEmptyForBlankInput()
    {
        Assert.Empty(YandexSearchResponseParser.ParseXml("", 10));
        Assert.Empty(YandexSearchResponseParser.ParseXml("  ", 10));
    }

    [Fact]
    public void ParseXml_SkipsDocsWithoutUrlAndAppliesLimit()
    {
        var links = YandexSearchResponseParser.ParseXml("""
            <?xml version="1.0" encoding="utf-8"?>
            <yandexsearch version="1.0">
              <response>
                <results>
                  <grouping>
                    <group>
                      <doc>
                        <title>No url result</title>
                      </doc>
                    </group>
                    <group>
                      <doc>
                        <url>https://a.example</url>
                        <domain>a.example</domain>
                        <title>A</title>
                      </doc>
                    </group>
                    <group>
                      <doc>
                        <url>https://b.example</url>
                        <domain>b.example</domain>
                        <title>B</title>
                      </doc>
                    </group>
                  </grouping>
                </results>
              </response>
            </yandexsearch>
            """, 1);

        var link = Assert.Single(links);
        Assert.Equal("https://a.example", link.Url);
    }
}
