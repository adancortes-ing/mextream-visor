using MeXtream.Windows.Resources;
using MeXtream.Windows.Services;

namespace MeXtream.Windows.ViewModels;

public sealed class MiEspacioViewModel : ScreenViewModelBase
{
    public MiEspacioViewModel()
        : base(
            Strings.TabMiEspacio,
            Strings.MiEspacioHeading,
            Strings.MiEspacioMessage,
            Strings.MiEspacioHint,
            AssetPaths.UserIcon)
    {
    }
}
