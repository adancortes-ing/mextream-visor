using MeXtream.Windows.Resources;
using MeXtream.Windows.Services;
using MeXtream.Windows.ViewModels;
using Xunit;

namespace MeXtream.Windows.Tests;

public sealed class MainViewModelTests
{
    private sealed class FixedClock(DateTimeOffset now) : IClock
    {
        public DateTimeOffset Now { get; } = now;
    }

    private static NavigationTabViewModel[] CreateTabs()
    {
        return
        [
            new NavigationTabViewModel("inicio", Strings.TabInicio, AssetPaths.HomeIcon, new InicioViewModel()),
            new NavigationTabViewModel("peliculas", Strings.TabPeliculas, AssetPaths.FilmIcon, new PeliculasViewModel()),
            new NavigationTabViewModel("series", Strings.TabSeries, AssetPaths.SeriesIcon, new SeriesViewModel()),
            new NavigationTabViewModel("tv-en-vivo", Strings.TabTvEnVivo, AssetPaths.LiveIcon, new TvEnVivoViewModel()),
            new NavigationTabViewModel("mi-espacio", Strings.TabMiEspacio, AssetPaths.UserIcon, new MiEspacioViewModel())
        ];
    }

    private static MainViewModel CreateViewModel(DateTimeOffset? now = null)
    {
        var clock = new FixedClock(now ?? new DateTimeOffset(2026, 12, 19, 10, 30, 0, TimeSpan.Zero));
        return new MainViewModel(CreateTabs(), new SystemDateFormatter(), clock);
    }

    [Fact]
    public void FiveTabsExistInFixedProductOrder()
    {
        var viewModel = CreateViewModel();

        Assert.Equal(5, viewModel.Tabs.Count);
        Assert.Equal(
            ["Inicio", "Películas", "Series", "TV en vivo", "Mi espacio"],
            viewModel.Tabs.Select(t => t.Title).ToArray());
        Assert.All(viewModel.Tabs, tab => Assert.False(string.IsNullOrWhiteSpace(tab.IconPath)));
    }

    [Fact]
    public void FirstTabIsSelectedOnStartup()
    {
        var viewModel = CreateViewModel();

        Assert.Same(viewModel.Tabs[0], viewModel.SelectedTab);
        Assert.IsType<InicioViewModel>(viewModel.CurrentViewModel);
        Assert.True(viewModel.Tabs[0].IsSelected);
        Assert.All(viewModel.Tabs.Skip(1), tab => Assert.False(tab.IsSelected));
    }

    [Fact]
    public void SelectingAnotherTabUpdatesSelectionAndCurrentScreen()
    {
        var viewModel = CreateViewModel();
        var changed = new List<string?>();
        viewModel.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        viewModel.SelectTabCommand.Execute(viewModel.Tabs[2]);

        Assert.Same(viewModel.Tabs[2], viewModel.SelectedTab);
        Assert.IsType<SeriesViewModel>(viewModel.CurrentViewModel);
        Assert.False(viewModel.Tabs[0].IsSelected);
        Assert.True(viewModel.Tabs[2].IsSelected);
        Assert.Contains(nameof(MainViewModel.SelectedTab), changed);
        Assert.Contains(nameof(MainViewModel.CurrentViewModel), changed);
    }

    [Fact]
    public void SelectingSameOrForeignTabIsIgnored()
    {
        var viewModel = CreateViewModel();
        var foreign = new NavigationTabViewModel("otra", "Otra", AssetPaths.HomeIcon, new InicioViewModel());
        var events = 0;
        viewModel.PropertyChanged += (_, _) => events++;

        viewModel.SelectTabCommand.Execute(viewModel.Tabs[0]);
        viewModel.SelectTabCommand.Execute(foreign);
        viewModel.SelectTabCommand.Execute(null);

        Assert.Same(viewModel.Tabs[0], viewModel.SelectedTab);
        Assert.Equal(0, events);
    }

    [Fact]
    public void TodayTextUsesRegionalFormatterAndInjectedClock()
    {
        var now = new DateTimeOffset(2026, 12, 19, 10, 30, 0, TimeSpan.Zero);
        var viewModel = CreateViewModel(now);

        Assert.Equal(new SystemDateFormatter().FormatDate(now), viewModel.TodayText);
        Assert.False(string.IsNullOrWhiteSpace(viewModel.TodayText));
    }
}
