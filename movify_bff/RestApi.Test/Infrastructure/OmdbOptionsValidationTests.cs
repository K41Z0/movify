using Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace RestApi.Text.Infrastructure;

public class OmdbOptionsValidationTests
{
    private static ServiceProvider BuildServiceProvider(Dictionary<string, string?> configValues)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configValues)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services
            .AddOptions<OmdbOptions>()
            .BindConfiguration(OmdbOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services.BuildServiceProvider();
    }

    [Fact]
    public void Validate_ValidHttpsUrlAndApiKey_Succeeds()
    {
        using var provider = BuildServiceProvider(new Dictionary<string, string?>
        {
            ["OmDb:Url"] = "https://www.omdbapi.com/",
            ["OmDb:ApiKey"] = "test-api-key"
        });

        var options = provider.GetRequiredService<IOptions<OmdbOptions>>().Value;

        Assert.Equal("https://www.omdbapi.com/", options.Url);
        Assert.Equal("test-api-key", options.ApiKey);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_MissingOrWhitespaceApiKey_ThrowsOptionsValidationException(string? apiKey)
    {
        using var provider = BuildServiceProvider(new Dictionary<string, string?>
        {
            ["OmDb:Url"] = "https://www.omdbapi.com/",
            ["OmDb:ApiKey"] = apiKey
        });

        Assert.Throws<OptionsValidationException>(() =>
            provider.GetRequiredService<IOptions<OmdbOptions>>().Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-a-url")]
    [InlineData("http://www.omdbapi.com/")]
    public void Validate_MissingInvalidOrHttpUrl_ThrowsOptionsValidationException(string? url)
    {
        using var provider = BuildServiceProvider(new Dictionary<string, string?>
        {
            ["OmDb:Url"] = url,
            ["OmDb:ApiKey"] = "test-api-key"
        });

        Assert.Throws<OptionsValidationException>(() =>
            provider.GetRequiredService<IOptions<OmdbOptions>>().Value);
    }
}
