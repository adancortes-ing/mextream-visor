using System.IO;

namespace MeXtream.Windows.Services;

/// <summary>
/// Obtiene la dirección base del Hub configurada en el equipo cliente.
/// </summary>
public interface IHubEndpointProvider
{
    Uri? GetEndpoint();
}

/// <summary>
/// Valida la dirección del Hub: solo HTTPS, sin credenciales ni rutas adicionales.
/// </summary>
public static class HubEndpointParser
{
    public static bool TryParse(string? value, out Uri? endpoint)
    {
        endpoint = null;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        if (!Uri.TryCreate(value.Trim(), UriKind.Absolute, out var parsed))
        {
            return false;
        }

        if (!string.Equals(parsed.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrEmpty(parsed.UserInfo)
            || !string.IsNullOrEmpty(parsed.Query)
            || !string.IsNullOrEmpty(parsed.Fragment)
            || parsed.AbsolutePath is not ("/" or ""))
        {
            return false;
        }

        endpoint = new Uri(parsed.GetLeftPart(UriPartial.Authority) + "/", UriKind.Absolute);
        return true;
    }
}

/// <summary>
/// Lee la dirección del Hub desde MEXTREAM_HUB_URL o desde %LOCALAPPDATA%/MeXtream/hub-endpoint.txt.
/// </summary>
public sealed class HubEndpointProvider : IHubEndpointProvider
{
    private const string EnvironmentVariableName = "MEXTREAM_HUB_URL";
    private const string ConfigFileName = "hub-endpoint.txt";

    private readonly Func<string?> _environmentReader;
    private readonly Func<string?> _configFileReader;

    public HubEndpointProvider()
        : this(
            () => Environment.GetEnvironmentVariable(EnvironmentVariableName),
            ReadLocalConfig)
    {
    }

    public HubEndpointProvider(Func<string?> environmentReader, Func<string?> configFileReader)
    {
        _environmentReader = environmentReader ?? throw new ArgumentNullException(nameof(environmentReader));
        _configFileReader = configFileReader ?? throw new ArgumentNullException(nameof(configFileReader));
    }

    public Uri? GetEndpoint()
    {
        if (HubEndpointParser.TryParse(_environmentReader(), out var fromEnvironment))
        {
            return fromEnvironment;
        }

        return HubEndpointParser.TryParse(_configFileReader(), out var fromFile) ? fromFile : null;
    }

    private static string? ReadLocalConfig()
    {
        try
        {
            var directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MeXtream");
            var path = Path.Combine(directory, ConfigFileName);
            return File.Exists(path) ? File.ReadAllText(path) : null;
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }
}
