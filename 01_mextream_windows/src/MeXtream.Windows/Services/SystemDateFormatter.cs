using System.Globalization;

namespace MeXtream.Windows.Services;

public sealed class SystemDateFormatter : IDateFormatter
{
    public string FormatDate(DateTimeOffset value, CultureInfo? culture = null)
    {
        return value.ToString("d", culture ?? CultureInfo.CurrentCulture);
    }

    public string FormatLongDate(DateTimeOffset value, CultureInfo? culture = null)
    {
        return value.ToString("D", culture ?? CultureInfo.CurrentCulture);
    }
}
