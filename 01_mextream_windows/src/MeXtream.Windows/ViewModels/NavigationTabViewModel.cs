namespace MeXtream.Windows.ViewModels;

/// <summary>
/// Representa una pestaña de la barra superior y su pantalla asociada.
/// </summary>
public sealed class NavigationTabViewModel : ViewModelBase
{
    private bool _isSelected;

    public NavigationTabViewModel(string key, string title, string iconPath, ScreenViewModelBase viewModel)
    {
        Key = key;
        Title = title;
        IconPath = iconPath;
        ViewModel = viewModel;
    }

    public string Key { get; }

    public string Title { get; }

    public string IconPath { get; }

    public ScreenViewModelBase ViewModel { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}
