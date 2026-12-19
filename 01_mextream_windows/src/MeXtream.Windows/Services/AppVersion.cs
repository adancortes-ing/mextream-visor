using System.Globalization;
using MeXtream.Windows.Resources;

namespace MeXtream.Windows.Services;

/// <summary>
/// Versión visible de Windows derivada de la versión del ensamblado (fase N = v0.N.0).
/// </summary>
public static class AppVersion
{
    private static readonly Version Current =
        typeof(AppVersion).Assembly.GetName().Version ?? new Version(0, 0, 0);

    public static int Major => Current.Major;

    public static int Minor => Current.Minor;

    public static int Patch => Math.Max(Current.Build, 0);

    public static string SemVer => $"{Major}.{Minor}.{Patch}";

    public static string DisplayText =>
        string.Format(CultureInfo.InvariantCulture, Strings.StatusVersionFormat, SemVer);
}
