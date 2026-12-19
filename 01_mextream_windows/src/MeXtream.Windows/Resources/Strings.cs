using System.Globalization;
using System.Resources;

namespace MeXtream.Windows.Resources;

/// <summary>
/// Acceso tipado a los textos de interfaz. Solo existe el recurso neutro en español.
/// </summary>
public static class Strings
{
    private static readonly ResourceManager Manager =
        new("MeXtream.Windows.Resources.Strings", typeof(Strings).Assembly);

    public static string AppTitle => Get(nameof(AppTitle));
    public static string BrandName => Get(nameof(BrandName));
    public static string BrandSubName => Get(nameof(BrandSubName));
    public static string TabInicio => Get(nameof(TabInicio));
    public static string TabPeliculas => Get(nameof(TabPeliculas));
    public static string TabSeries => Get(nameof(TabSeries));
    public static string TabTvEnVivo => Get(nameof(TabTvEnVivo));
    public static string TabMiEspacio => Get(nameof(TabMiEspacio));
    public static string EmptyBadge => Get(nameof(EmptyBadge));
    public static string InicioHeading => Get(nameof(InicioHeading));
    public static string InicioMessage => Get(nameof(InicioMessage));
    public static string InicioHint => Get(nameof(InicioHint));
    public static string PeliculasHeading => Get(nameof(PeliculasHeading));
    public static string PeliculasMessage => Get(nameof(PeliculasMessage));
    public static string PeliculasHint => Get(nameof(PeliculasHint));
    public static string SeriesHeading => Get(nameof(SeriesHeading));
    public static string SeriesMessage => Get(nameof(SeriesMessage));
    public static string SeriesHint => Get(nameof(SeriesHint));
    public static string TvEnVivoHeading => Get(nameof(TvEnVivoHeading));
    public static string TvEnVivoMessage => Get(nameof(TvEnVivoMessage));
    public static string TvEnVivoHint => Get(nameof(TvEnVivoHint));
    public static string MiEspacioHeading => Get(nameof(MiEspacioHeading));
    public static string MiEspacioMessage => Get(nameof(MiEspacioMessage));
    public static string MiEspacioHint => Get(nameof(MiEspacioHint));
    public static string HubCheckingTitle => Get(nameof(HubCheckingTitle));
    public static string HubCheckingDetail => Get(nameof(HubCheckingDetail));
    public static string HubConnectedTitle => Get(nameof(HubConnectedTitle));
    public static string HubConnectedDetail => Get(nameof(HubConnectedDetail));
    public static string HubUnavailableTitle => Get(nameof(HubUnavailableTitle));
    public static string HubUnavailableAction => Get(nameof(HubUnavailableAction));
    public static string HubCertificateTitle => Get(nameof(HubCertificateTitle));
    public static string HubCertificateAction => Get(nameof(HubCertificateAction));
    public static string HubResponseTitle => Get(nameof(HubResponseTitle));
    public static string HubResponseAction => Get(nameof(HubResponseAction));
    public static string HubNotConfiguredTitle => Get(nameof(HubNotConfiguredTitle));
    public static string HubNotConfiguredAction => Get(nameof(HubNotConfiguredAction));
    public static string HubRetryButton => Get(nameof(HubRetryButton));
    public static string StatusVersionFormat => Get(nameof(StatusVersionFormat));
    public static string StatusCredits => Get(nameof(StatusCredits));

    private static string Get(string key)
    {
        return Manager.GetString(key, CultureInfo.CurrentUICulture) ?? string.Empty;
    }
}
