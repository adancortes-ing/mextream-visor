using MeXtream.Windows.Resources;
using MeXtream.Windows.Services;

namespace MeXtream.Windows.ViewModels;

public sealed class PeliculasViewModel : ScreenViewModelBase
{
    public PeliculasViewModel()
        : base(
            Strings.TabPeliculas,
            Strings.PeliculasHeading,
            Strings.PeliculasMessage,
            Strings.PeliculasHint,
            AssetPaths.FilmIcon)
    {
    }
}
