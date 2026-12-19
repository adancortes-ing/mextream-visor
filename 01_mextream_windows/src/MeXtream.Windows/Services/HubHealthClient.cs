using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Text.Json;

namespace MeXtream.Windows.Services;

/// <summary>
/// Consulta GET /api/v1/health por HTTPS validando la huella SHA-256 fijada del certificado.
/// </summary>
public sealed class HubHealthClient : IHubHealthClient
{
    private const string HealthPath = "api/v1/health";
    private const string ServerTimeHeader = "X-Server-Time";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IHubEndpointProvider _endpointProvider;
    private readonly byte[] _pinnedFingerprint;
    private readonly TimeSpan _timeout;
    private readonly HttpMessageHandler? _handler;

    public HubHealthClient(
        IHubEndpointProvider endpointProvider,
        string pinnedFingerprint = HubPinnedCertificate.Sha256,
        TimeSpan? timeout = null,
        HttpMessageHandler? handler = null)
    {
        _endpointProvider = endpointProvider ?? throw new ArgumentNullException(nameof(endpointProvider));
        _pinnedFingerprint = HubPinnedCertificate.Parse(pinnedFingerprint);
        _timeout = timeout ?? TimeSpan.FromSeconds(5);
        if (_timeout <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(timeout));
        }

        _handler = handler;
    }

    public async Task<HubHealthResult> CheckAsync(CancellationToken cancellationToken)
    {
        var baseAddress = _endpointProvider.GetEndpoint();
        if (baseAddress is null)
        {
            return new HubHealthResult(HubHealthStatus.NotConfigured, null);
        }

        var pinRejected = new StrongBox<bool>(false);
        using var ownedHandler = _handler is null ? CreatePinnedHandler(pinRejected) : null;
        using var client = new HttpClient(_handler ?? ownedHandler!, disposeHandler: false)
        {
            BaseAddress = new Uri(baseAddress.GetLeftPart(UriPartial.Authority) + "/", UriKind.Absolute),
            Timeout = _timeout
        };

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, HealthPath);
            request.Headers.Accept.ParseAdd("application/json");

            using var response = await client
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                return UnexpectedResponse();
            }

            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            var payload = JsonSerializer.Deserialize<HealthPayload>(body, JsonOptions);
            if (payload is null
                || !string.Equals(payload.Status, "ok", StringComparison.Ordinal)
                || string.IsNullOrWhiteSpace(payload.ServerTimeUtc)
                || !DateTimeOffset.TryParse(
                    payload.ServerTimeUtc,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                    out var serverTime)
                || !response.Headers.TryGetValues(ServerTimeHeader, out var headerValues)
                || !string.Equals(headerValues.FirstOrDefault(), payload.ServerTimeUtc, StringComparison.Ordinal))
            {
                return UnexpectedResponse();
            }

            return new HubHealthResult(HubHealthStatus.Healthy, serverTime);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Unavailable();
        }
        catch (AuthenticationException)
        {
            return pinRejected.Value ? CertificateMismatch() : Unavailable();
        }
        catch (HttpRequestException)
        {
            return pinRejected.Value ? CertificateMismatch() : Unavailable();
        }
        catch (IOException)
        {
            return Unavailable();
        }
        catch (SocketException)
        {
            return Unavailable();
        }
        catch (JsonException)
        {
            return UnexpectedResponse();
        }
        catch (NotSupportedException)
        {
            return UnexpectedResponse();
        }
    }

    private SocketsHttpHandler CreatePinnedHandler(StrongBox<bool> pinRejected)
    {
        return new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            UseCookies = false,
            UseProxy = false,
            ConnectTimeout = _timeout,
            PooledConnectionLifetime = TimeSpan.FromMinutes(2),
            AutomaticDecompression = DecompressionMethods.None,
            SslOptions = new SslClientAuthenticationOptions
            {
                EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
                RemoteCertificateValidationCallback = (_, certificate, _, _) =>
                {
                    var matches = HubPinnedCertificate.Matches(certificate, _pinnedFingerprint);
                    if (!matches)
                    {
                        pinRejected.Value = true;
                    }

                    return matches;
                }
            }
        };
    }

    private static HubHealthResult Unavailable() => new(HubHealthStatus.Unavailable, null);

    private static HubHealthResult CertificateMismatch() => new(HubHealthStatus.CertificateMismatch, null);

    private static HubHealthResult UnexpectedResponse() => new(HubHealthStatus.UnexpectedResponse, null);

    private sealed record HealthPayload(string? Status, string? ServerTimeUtc);
}
