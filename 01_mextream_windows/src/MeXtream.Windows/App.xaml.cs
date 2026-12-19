using System.Windows;
using MeXtream.Windows.Resources;
using MeXtream.Windows.Services;
using MeXtream.Windows.ViewModels;

namespace MeXtream.Windows;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var tabs = new[]
        {
            new NavigationTabViewModel("inicio", Strings.TabInicio, AssetPaths.HomeIcon, new InicioViewModel()),
            new NavigationTabViewModel("peliculas", Strings.TabPeliculas, AssetPaths.FilmIcon, new PeliculasViewModel()),
            new NavigationTabViewModel("series", Strings.TabSeries, AssetPaths.SeriesIcon, new SeriesViewModel()),
            new NavigationTabViewModel("tv-en-vivo", Strings.TabTvEnVivo, AssetPaths.LiveIcon, new TvEnVivoViewModel()),
            new NavigationTabViewModel("mi-espacio", Strings.TabMiEspacio, AssetPaths.UserIcon, new MiEspacioViewModel())
        };

        var mainViewModel = new MainViewModel(tabs, new SystemDateFormatter(), new SystemClock());
        var hubConnectionViewModel = new HubConnectionViewModel(
            new HubHealthClient(new HubEndpointProvider()));
        var window = new MainWindow { DataContext = mainViewModel };
        window.StatusBar.DataContext = hubConnectionViewModel;
        MainWindow = window;
        window.Show();
        _ = hubConnectionViewModel.CheckAsync();
    }
}
