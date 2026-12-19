using MeXtream.Windows.Resources;
using MeXtream.Windows.Services;

namespace MeXtream.Windows.ViewModels;

public sealed class SeriesViewModel : ScreenViewModelBase
{
    public SeriesViewModel()
        : base(
            Strings.TabSeries,
            Strings.SeriesHeading,
            Strings.SeriesMessage,
            Strings.SeriesHint,
            AssetPaths.SeriesIcon)
    {
    }
}
