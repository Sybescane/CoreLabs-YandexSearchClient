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
            options.Auth.ApiKey = "test-key";
        });

        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IWebSearchClient>());
    }

    [Fact]
    public void AddYandexSearchClient_ResolvesAuthProvider()
    {
        var services = new ServiceCollection();
        services.AddYandexSearchClient(options =>
        {
            options.FolderId = "folder-1";
            options.Auth.ApiKey = "test-key";
        });

        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IYandexSearchAuthProvider>());
    }

    [Theory]
    [InlineData("", "test-key")]
    [InlineData("folder-1", "")]
    public void AddYandexSearchClient_FailsOptionsValidationWhenOptionsAreInvalid(
        string folderId,
        string apiKey)
    {
        var services = new ServiceCollection();
        services.AddYandexSearchClient(options =>
        {
            options.FolderId = folderId;
            options.Auth.ApiKey = apiKey;
        });

        using var provider = services.BuildServiceProvider();

        Assert.Throws<OptionsValidationException>(
            () => provider.GetRequiredService<IWebSearchClient>());
    }

    [Fact]
    public void AddYandexSearchClient_FailsValidationWhenAuthorizedKeyDataIsIncomplete()
    {
        var services = new ServiceCollection();
        services.AddYandexSearchClient(options =>
        {
            options.FolderId = "folder-1";
            options.Auth.Type = YandexSearchAuthType.AuthorizedKey;
            options.Auth.ServiceAccountId = "sa-1";
        });

        using var provider = services.BuildServiceProvider();

        var exception = Assert.Throws<OptionsValidationException>(
            () => provider.GetRequiredService<IWebSearchClient>());
        Assert.Contains("auth", exception.Message);
    }

    [Fact]
    public void AddYandexSearchClient_AcceptsCompleteAuthorizedKeyOptions()
    {
        var services = new ServiceCollection();
        services.AddYandexSearchClient(options =>
        {
            options.FolderId = "folder-1";
            options.Auth.Type = YandexSearchAuthType.AuthorizedKey;
            options.Auth.ServiceAccountId = "sa-1";
            options.Auth.KeyId = "key-1";
            options.Auth.PrivateKeyPem = "pem";
        });

        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IWebSearchClient>());
    }
}
