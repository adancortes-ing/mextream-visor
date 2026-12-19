namespace MeXtream.Windows.Services;

/// <summary>
/// Fuente de tiempo local para que los ViewModels sean comprobables sin depender del reloj real.
/// </summary>
public interface IClock
{
    DateTimeOffset Now { get; }
}
