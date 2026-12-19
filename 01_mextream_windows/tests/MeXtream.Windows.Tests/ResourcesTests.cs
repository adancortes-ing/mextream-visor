using System.IO;
using System.Xml.Linq;
using MeXtream.Windows.Resources;
using Xunit;

namespace MeXtream.Windows.Tests;

public sealed class ResourcesTests
{
    [Fact]
    public void AllVisibleStringsAreSpanishResources()
    {
        Assert.Equal("MeXtream Visor", Strings.AppTitle);
        Assert.Equal("Inicio", Strings.TabInicio);
        Assert.Equal("Películas", Strings.TabPeliculas);
        Assert.Equal("Series", Strings.TabSeries);
        Assert.Equal("TV en vivo", Strings.TabTvEnVivo);
        Assert.Equal("Mi espacio", Strings.TabMiEspacio);

        Assert.NotEmpty(Strings.InicioHeading);
        Assert.NotEmpty(Strings.InicioMessage);
        Assert.NotEmpty(Strings.InicioHint);
        Assert.NotEmpty(Strings.PeliculasMessage);
        Assert.NotEmpty(Strings.SeriesMessage);
        Assert.NotEmpty(Strings.TvEnVivoMessage);
        Assert.NotEmpty(Strings.MiEspacioMessage);
        Assert.NotEmpty(Strings.EmptyBadge);
        Assert.NotEmpty(Strings.HubCheckingTitle);
        Assert.NotEmpty(Strings.HubConnectedTitle);
        Assert.NotEmpty(Strings.HubUnavailableTitle);
        Assert.NotEmpty(Strings.HubUnavailableAction);
        Assert.NotEmpty(Strings.HubCertificateTitle);
        Assert.NotEmpty(Strings.HubCertificateAction);
        Assert.NotEmpty(Strings.HubResponseTitle);
        Assert.NotEmpty(Strings.HubResponseAction);
        Assert.NotEmpty(Strings.HubNotConfiguredTitle);
        Assert.NotEmpty(Strings.HubNotConfiguredAction);
        Assert.NotEmpty(Strings.HubRetryButton);
        Assert.NotEmpty(Strings.StatusVersionFormat);
        Assert.NotEmpty(Strings.StatusCredits);
    }

    [Fact]
    public void OnlyOneNeutralSpanishResourceFileExists()
    {
        var fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures");
        var resxFiles = Directory.GetFiles(fixtures, "*.resx");
        Assert.Single(resxFiles);
        Assert.Equal("Strings.resx", Path.GetFileName(resxFiles[0]));

        var document = XDocument.Load(resxFiles[0]);
        var values = document.Descendants("data")
            .Select(d => new
            {
                Name = (string?)d.Attribute("name"),
                Value = d.Element("value")?.Value
            })
            .ToArray();

        Assert.All(values, entry => Assert.False(string.IsNullOrWhiteSpace(entry.Value)));
        Assert.DoesNotContain(values, entry => entry.Name!.Contains(".en", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(values, entry => entry.Name == "InicioHeading" && entry.Value == "Tu sala está lista.");
    }
}
