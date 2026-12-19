using MeXtream.Windows.Resources;
using MeXtream.Windows.Services;

namespace MeXtream.Windows.ViewModels;

public sealed class InicioViewModel : ScreenViewModelBase
{
    public InicioViewModel()
        : base(
            Strings.TabInicio,
            Strings.InicioHeading,
            Strings.InicioMessage,
            Strings.InicioHint,
            AssetPaths.HomeIcon)
    {
    }
}
