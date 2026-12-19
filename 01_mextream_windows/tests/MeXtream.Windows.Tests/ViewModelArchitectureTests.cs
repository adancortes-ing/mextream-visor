using System.Reflection;
using MeXtream.Windows.ViewModels;
using Xunit;

namespace MeXtream.Windows.Tests;

public sealed class ViewModelArchitectureTests
{
    private static readonly Assembly WindowsAssembly = typeof(MainViewModel).Assembly;

    [Fact]
    public void EachScreenHasItsOwnSmallSealedViewModel()
    {
        var screenTypes = new[]
        {
            typeof(InicioViewModel),
            typeof(PeliculasViewModel),
            typeof(SeriesViewModel),
            typeof(TvEnVivoViewModel),
            typeof(MiEspacioViewModel)
        };

        Assert.Equal(screenTypes.Length, screenTypes.Distinct().Count());
        Assert.All(screenTypes, type =>
        {
            Assert.True(type.IsSealed);
            Assert.True(typeof(ScreenViewModelBase).IsAssignableFrom(type));
            Assert.Empty(type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly));
            Assert.Single(type.GetConstructors());
        });
    }

    [Fact]
    public void ShellViewModelOnlyCoordinatesNavigation()
    {
        var declaredProperties = typeof(MainViewModel)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Select(p => p.Name)
            .OrderBy(name => name)
            .ToArray();

        Assert.Equal(
            ["CurrentViewModel", "SelectedTab", "SelectTabCommand", "Tabs", "TodayText"],
            declaredProperties);

        var declaredMethods = typeof(MainViewModel)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Select(m => m.Name)
            .ToArray();

        Assert.DoesNotContain(declaredMethods, name => name.Contains("Catalog", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(declaredMethods, name => name.Contains("Playback", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(declaredMethods, name => name.Contains("Profile", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void EveryConcreteViewModelInNamespaceIsSmallAndSealed()
    {
        var viewModelTypes = WindowsAssembly.GetTypes()
            .Where(t => t.Namespace == typeof(MainViewModel).Namespace && t.IsClass && !t.IsAbstract)
            .ToArray();

        Assert.NotEmpty(viewModelTypes);
        Assert.All(viewModelTypes, type => Assert.True(type.IsSealed, type.FullName));

        var largestDeclaredSurface = viewModelTypes
            .Select(t => new
            {
                t.Name,
                Members = t.GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Length
            })
            .OrderByDescending(x => x.Members)
            .First();

        Assert.True(largestDeclaredSurface.Members <= 12, $"{largestDeclaredSurface.Name} expone demasiada superficie para un ViewModel pequeño.");
    }
}
