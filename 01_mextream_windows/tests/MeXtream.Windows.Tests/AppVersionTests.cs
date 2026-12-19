using MeXtream.Windows.Resources;
using MeXtream.Windows.Services;
using Xunit;

namespace MeXtream.Windows.Tests;

public sealed class AppVersionTests
{
    [Fact]
    public void PhaseOneExposesVersionZeroPointOnePointZero()
    {
        Assert.Equal(0, AppVersion.Major);
        Assert.Equal(1, AppVersion.Minor);
        Assert.Equal(0, AppVersion.Patch);
        Assert.Equal("0.1.0", AppVersion.SemVer);
        Assert.Equal("MeXtream Visor v0.1.0", AppVersion.DisplayText);
    }

    [Fact]
    public void DisplayedVersionMatchesAssemblyVersion()
    {
        var assemblyVersion = typeof(AppVersion).Assembly.GetName().Version;
        Assert.NotNull(assemblyVersion);
        Assert.Equal(assemblyVersion!.Major, AppVersion.Major);
        Assert.Equal(assemblyVersion.Minor, AppVersion.Minor);
        Assert.Equal(Math.Max(assemblyVersion.Build, 0), AppVersion.Patch);
    }

    [Fact]
    public void CreditsUseTheExactRequestedText()
    {
        Assert.Equal("Developed by: Adán Cortés | Corlogic Copyright ©2026", Strings.StatusCredits);
    }
}
