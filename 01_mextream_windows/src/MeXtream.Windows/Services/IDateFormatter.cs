using System.Globalization;

namespace MeXtream.Windows.Services;

/// <summary>
/// Formatea fechas según la región del sistema (RF-M0-02).
/// </summary>
public interface IDateFormatter
{
    string FormatDate(DateTimeOffset value, CultureInfo? culture = null);

    string FormatLongDate(DateTimeOffset value, CultureInfo? culture = null);
}
