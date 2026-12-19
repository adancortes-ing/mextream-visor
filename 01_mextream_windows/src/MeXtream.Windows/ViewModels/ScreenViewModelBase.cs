namespace MeXtream.Windows.ViewModels;

/// <summary>
/// Datos de presentación de una pantalla vacía. Cada pestaña tiene su propio ViewModel pequeño.
/// </summary>
public abstract class ScreenViewModelBase : ViewModelBase
{
    protected ScreenViewModelBase(
        string title,
        string heading,
        string message,
        string hint,
        string iconPath)
    {
        Title = title;
        Heading = heading;
        Message = message;
        Hint = hint;
        IconPath = iconPath;
    }

    public string Title { get; }

    public string Heading { get; }

    public string Message { get; }

    public string Hint { get; }

    public string IconPath { get; }
}
