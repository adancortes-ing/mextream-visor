using System.Windows.Input;
using MeXtream.Windows.Infrastructure;
using MeXtream.Windows.Services;

namespace MeXtream.Windows.ViewModels;

/// <summary>
/// Coordina la barra de navegación y la pantalla activa; no contiene lógica de negocio.
/// </summary>
public sealed class MainViewModel : ViewModelBase
{
    private NavigationTabViewModel _selectedTab;
    private ScreenViewModelBase _currentViewModel;

    public MainViewModel(
        IEnumerable<NavigationTabViewModel> tabs,
        IDateFormatter dateFormatter,
        IClock clock)
    {
        ArgumentNullException.ThrowIfNull(tabs);
        ArgumentNullException.ThrowIfNull(dateFormatter);
        ArgumentNullException.ThrowIfNull(clock);

        var items = tabs.ToArray();
        if (items.Length == 0)
        {
            throw new ArgumentException("At least one navigation tab is required.", nameof(tabs));
        }

        Tabs = items;
        TodayText = dateFormatter.FormatDate(clock.Now);
        SelectTabCommand = new RelayCommand<NavigationTabViewModel>(SelectTab);

        _selectedTab = items[0];
        _selectedTab.IsSelected = true;
        _currentViewModel = _selectedTab.ViewModel;
    }

    public IReadOnlyList<NavigationTabViewModel> Tabs { get; }

    public NavigationTabViewModel SelectedTab => _selectedTab;

    public ScreenViewModelBase CurrentViewModel => _currentViewModel;

    public string TodayText { get; }

    public ICommand SelectTabCommand { get; }

    private void SelectTab(NavigationTabViewModel? tab)
    {
        if (tab is null || !Tabs.Contains(tab) || ReferenceEquals(_selectedTab, tab))
        {
            return;
        }

        _selectedTab.IsSelected = false;
        _selectedTab = tab;
        _selectedTab.IsSelected = true;
        _currentViewModel = tab.ViewModel;

        OnPropertyChanged(nameof(SelectedTab));
        OnPropertyChanged(nameof(CurrentViewModel));
    }
}
