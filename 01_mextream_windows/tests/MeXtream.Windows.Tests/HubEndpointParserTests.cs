using MeXtream.Windows.Services;
using Xunit;

namespace MeXtream.Windows.Tests;

public sealed class HubEndpointParserTests
{
    [Theory]
    [InlineData("https://mextream-hub:5081", "https://mextream-hub:5081/")]
    [InlineData("  https://hub.example/  ", "https://hub.example/")]
    [InlineData("https://[::1]:5081", "https://[::1]:5081/")]
    public void TryParseAcceptsHttpsAuthorityOnly(string value, string expected)
    {
        Assert.True(HubEndpointParser.TryParse(value, out var endpoint));
        Assert.Equal(expected, endpoint!.AbsoluteUri);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("http://mextream-hub:5081")]
    [InlineData("https://user:secret@mextream-hub:5081")]
    [InlineData("https://mextream-hub:5081/api/v1")]
    [InlineData("https://mextream-hub:5081/?token=secret")]
    [InlineData("https://mextream-hub:5081/#fragment")]
    public void TryParseRejectsNonHttpsCredentialsOrPaths(string? value)
    {
        Assert.False(HubEndpointParser.TryParse(value, out var endpoint));
        Assert.Null(endpoint);
    }

    [Fact]
    public void ProviderPrefersEnvironmentAndFallsBackToLocalConfiguration()
    {
        var provider = new HubEndpointProvider(
            () => "https://env-hub:5081",
            () => "https://file-hub:5081");
        Assert.Equal("https://env-hub:5081/", provider.GetEndpoint()!.AbsoluteUri);

        var fallback = new HubEndpointProvider(
            () => "http://insecure-hub:5081",
            () => "https://file-hub:5081");
        Assert.Equal("https://file-hub:5081/", fallback.GetEndpoint()!.AbsoluteUri);

        var missing = new HubEndpointProvider(() => null, () => "");
        Assert.Null(missing.GetEndpoint());
    }
}
