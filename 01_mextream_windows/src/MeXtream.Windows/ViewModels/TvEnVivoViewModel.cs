using MeXtream.Windows.Resources;
using MeXtream.Windows.Services;

namespace MeXtream.Windows.ViewModels;

public sealed class TvEnVivoViewModel : ScreenViewModelBase
{
    public TvEnVivoViewModel()
        : base(
            Strings.TabTvEnVivo,
            Strings.TvEnVivoHeading,
            Strings.TvEnVivoMessage,
            Strings.TvEnVivoHint,
            AssetPaths.LiveIcon)
    {
    }
}
