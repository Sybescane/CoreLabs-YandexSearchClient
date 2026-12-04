using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CoreLabs.YandexSearch.Client.UnitTests;

public sealed class YandexSearchClientServiceCollectionExtensionsTests
{
    [Fact]
    public void AddYandexSearchClient_ResolvesClientWhenOptionsAreValid()
    {
        var services = new ServiceCollection();
        services.AddYandexSearchClient(options =>
        {
            options.FolderId = "folder-1";
            options.Auth = "test-token";
        });

        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IYandexSearchClient>());
    }

    [Theory]
    [InlineData("", "test-token", "folder id")]
    [InlineData("folder-1", "", "auth")]
    public void AddYandexSearchClient_FailsOptionsValidationWhenOptionsAreInvalid(
        string folderId,
        string auth,
        string expectedMessagePart)
    {
        var services = new ServiceCollection();
        services.AddYandexSearchClient(options =>
        {
            options.FolderId = folderId;
            options.Auth = auth;
        });

        using var provider = services.BuildServiceProvider();

        var exception = Assert.Throws<OptionsValidationException>(
            () => provider.GetRequiredService<IYandexSearchClient>());
        Assert.Contains(expectedMessagePart, exception.Message);
    }
}
