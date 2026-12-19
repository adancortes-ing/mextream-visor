using System.IO;
using System.Xml.Linq;
using Xunit;

namespace MeXtream.Windows.Tests;

public sealed class ThemeTokensTests
{
    private static readonly XNamespace Xaml = "http://schemas.microsoft.com/winfx/2006/xaml";
    private static readonly XDocument Tokens = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Fixtures", "ThemeTokens.xaml"));

    [Theory]
    [InlineData("Ink950Color", "#FF060D0E")]
    [InlineData("Ink900Color", "#FF0A1517")]
    [InlineData("Ink850Color", "#FF0E1D20")]
    [InlineData("Ink800Color", "#FF13272B")]
    [InlineData("TextPrimaryColor", "#FFF1F6F1")]
    [InlineData("TextSecondaryColor", "#FFB7CBC5")]
    [InlineData("AccentBeamColor", "#FF63F1D0")]
    [InlineData("AccentEmberColor", "#FFFF9A6C")]
    public void ColorTokenMatchesApprovedIdentity(string key, string expected)
    {
        var element = Tokens.Descendants().Single(e => (string?)e.Attribute(Xaml + "Key") == key);
        Assert.Equal(expected, element.Value.Trim());
    }

    [Fact]
    public void WindowBackgroundIsDarkAndUsesInk950()
    {
        var brush = Tokens.Descendants().Single(e => (string?)e.Attribute(Xaml + "Key") == "WindowBackgroundBrush");
        Assert.Equal("{StaticResource Ink950Color}", brush.Attribute("Color")?.Value);
        Assert.Equal("#FF060D0E", Tokens.Descendants().Single(e => (string?)e.Attribute(Xaml + "Key") == "Ink950Color").Value.Trim());
    }

    [Theory]
    [InlineData("WindowBackgroundBrush")]
    [InlineData("ChromeBrush")]
    [InlineData("SurfaceBrush")]
    [InlineData("SurfaceRaisedBrush")]
    [InlineData("HairlineBrush")]
    [InlineData("TextPrimaryBrush")]
    [InlineData("TextSecondaryBrush")]
    [InlineData("AccentBrush")]
    [InlineData("EmberBrush")]
    [InlineData("FocusBrush")]
    [InlineData("BrandGradientBrush")]
    public void RequiredBrushTokenExists(string key)
    {
        Assert.Contains(Tokens.Descendants(), e => (string?)e.Attribute(Xaml + "Key") == key);
    }

    [Fact]
    public void ThereIsNoLightThemeTokenDictionary()
    {
        var keys = Tokens.Descendants()
            .Select(e => (string?)e.Attribute(Xaml + "Key"))
            .Where(k => k is not null)
            .ToArray();

        Assert.DoesNotContain(keys, k => k!.Contains("LightTheme", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(keys, k => k!.Contains("ThemeLight", StringComparison.OrdinalIgnoreCase));
    }
}
