using System.Globalization;
using MeXtream.Windows.Services;
using Xunit;

namespace MeXtream.Windows.Tests;

public sealed class SystemDateFormatterTests
{
    private static readonly DateTimeOffset Sample = new(2026, 12, 19, 10, 30, 0, TimeSpan.Zero);
    private readonly SystemDateFormatter _formatter = new();

    [Fact]
    public void ShortAndLongDateFollowRequestedRegionalCulture()
    {
        var mexican = CultureInfo.GetCultureInfo("es-MX");
        var american = CultureInfo.GetCultureInfo("en-US");

        Assert.Equal("19/12/2026", _formatter.FormatDate(Sample, mexican));
        Assert.Equal("12/19/2026", _formatter.FormatDate(Sample, american));
        Assert.Contains("diciembre", _formatter.FormatLongDate(Sample, mexican));
        Assert.Contains("December", _formatter.FormatLongDate(Sample, american));
    }

    [Fact]
    public void DefaultFormattingFollowsCurrentSystemCulture()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-MX");
            var spanish = _formatter.FormatDate(Sample);

            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            var english = _formatter.FormatDate(Sample);

            Assert.Equal("19/12/2026", spanish);
            Assert.Equal("12/19/2026", english);
            Assert.NotEqual(spanish, english);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}
