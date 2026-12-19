using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using MeXtream.Windows.Services;
using Xunit;

namespace MeXtream.Windows.Tests;

public sealed class HubHealthClientTests
{
    private sealed class FixedEndpointProvider(Uri? endpoint) : IHubEndpointProvider
    {
        public Uri? GetEndpoint() => endpoint;
    }

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder)
        : HttpMessageHandler
    {
        public int Calls { get; private set; }

        public HttpMethod? LastMethod { get; private set; }

        public Uri? LastRequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            LastMethod = request.Method;
            LastRequestUri = request.RequestUri;
            return responder(request, cancellationToken);
        }
    }

    private sealed class LoopbackTlsServer : IAsyncDisposable
    {
        private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
        private readonly X509Certificate2 _certificate = TestCertificateFactory.CreateSelfSigned();
        private readonly CancellationTokenSource _cancellation = new();
        private readonly Task _acceptTask;
        private readonly Func<string, (int StatusCode, string Body, string? ServerTimeHeader)> _responseFactory;

        public LoopbackTlsServer(Func<string, (int StatusCode, string Body, string? ServerTimeHeader)>? responseFactory = null)
        {
            _responseFactory = responseFactory ?? DefaultResponse;
            _listener.Start();
            Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
            _acceptTask = Task.Run(AcceptLoopAsync);
        }

        public int Port { get; }

        public List<string> Requests { get; } = [];

        public string Fingerprint => Convert.ToHexString(_certificate.GetCertHash(HashAlgorithmName.SHA256));

        public async ValueTask DisposeAsync()
        {
            _cancellation.Cancel();
            _listener.Stop();
            try
            {
                await _acceptTask;
            }
            catch
            {
                // El servidor de prueba se detiene al terminar cada caso.
            }

            _cancellation.Dispose();
            _certificate.Dispose();
        }

        private static (int StatusCode, string Body, string? ServerTimeHeader) DefaultResponse(string path)
        {
            const string serverTime = "2026-12-19T10:30:00.000Z";
            return (200, $"{{\"status\":\"ok\",\"serverTimeUtc\":\"{serverTime}\"}}", serverTime);
        }

        private async Task AcceptLoopAsync()
        {
            while (!_cancellation.IsCancellationRequested)
            {
                TcpClient client;
                try
                {
                    client = await _listener.AcceptTcpClientAsync(_cancellation.Token);
                }
                catch
                {
                    break;
                }

                _ = HandleClientAsync(client);
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            using (client)
            using (var ssl = new SslStream(client.GetStream(), leaveInnerStreamOpen: false))
            {
                try
                {
                    await ssl.AuthenticateAsServerAsync(
                        new SslServerAuthenticationOptions
                        {
                            ServerCertificate = _certificate,
                            ClientCertificateRequired = false,
                            EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13
                        },
                        _cancellation.Token);

                    var buffer = new byte[4096];
                    var requestText = new StringBuilder();
                    int read;
                    while (!requestText.ToString().Contains("\r\n\r\n", StringComparison.Ordinal)
                           && (read = await ssl.ReadAsync(buffer, _cancellation.Token)) > 0)
                    {
                        requestText.Append(Encoding.ASCII.GetString(buffer, 0, read));
                    }

                    var requestLine = requestText.ToString().Split("\r\n")[0];
                    var parts = requestLine.Split(' ');
                    var path = parts.Length > 1 ? parts[1] : string.Empty;
                    lock (Requests)
                    {
                        Requests.Add(path);
                    }

                    var response = _responseFactory(path);
                    var body = Encoding.UTF8.GetBytes(response.Body);
                    var headers = new StringBuilder()
                        .Append("HTTP/1.1 ")
                        .Append(response.StatusCode)
                        .Append(response.StatusCode == 200 ? " OK" : " Error")
                        .Append("\r\nContent-Type: application/json; charset=utf-8\r\nContent-Length: ")
                        .Append(body.Length)
                        .Append("\r\nConnection: close\r\n");
                    if (response.ServerTimeHeader is not null)
                    {
                        headers.Append("X-Server-Time: ").Append(response.ServerTimeHeader).Append("\r\n");
                    }

                    headers.Append("\r\n");
                    await ssl.WriteAsync(Encoding.ASCII.GetBytes(headers.ToString()), _cancellation.Token);
                    await ssl.WriteAsync(body, _cancellation.Token);
                    await ssl.FlushAsync(_cancellation.Token);
                }
                catch
                {
                    // Un rechazo de huella o un cierre del cliente es esperado en las pruebas negativas.
                }
            }
        }
    }

    [Fact]
    public async Task CheckAsyncReadsHealthAndReturnsServerTimeWhenPinnedFingerprintMatches()
    {
        await using var server = new LoopbackTlsServer();
        var provider = new FixedEndpointProvider(new Uri($"https://127.0.0.1:{server.Port}/"));
        var pinnedWithSeparators = string.Join(":", Enumerable.Range(0, 32)
            .Select(index => server.Fingerprint.Substring(index * 2, 2)));
        var client = new HubHealthClient(provider, pinnedWithSeparators, TimeSpan.FromSeconds(2));

        var result = await client.CheckAsync(CancellationToken.None);

        Assert.Equal(HubHealthStatus.Healthy, result.Status);
        Assert.Equal(
            DateTimeOffset.Parse("2026-12-19T10:30:00.000Z", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal),
            result.ServerTimeUtc);
        Assert.Equal(["/api/v1/health"], server.Requests);
    }

    [Fact]
    public async Task CheckAsyncRejectsCertificateWithDifferentPinnedFingerprint()
    {
        await using var server = new LoopbackTlsServer();
        var provider = new FixedEndpointProvider(new Uri($"https://127.0.0.1:{server.Port}/"));
        var client = new HubHealthClient(provider, HubPinnedCertificate.Sha256, TimeSpan.FromSeconds(2));

        var result = await client.CheckAsync(CancellationToken.None);

        Assert.Equal(HubHealthStatus.CertificateMismatch, result.Status);
        Assert.Null(result.ServerTimeUtc);
        Assert.Empty(server.Requests);
    }

    [Fact]
    public async Task CheckAsyncReturnsNotConfiguredWhenNoEndpointExists()
    {
        var client = new HubHealthClient(new FixedEndpointProvider(null));

        var result = await client.CheckAsync(CancellationToken.None);

        Assert.Equal(HubHealthStatus.NotConfigured, result.Status);
    }

    [Fact]
    public async Task CheckAsyncReturnsUnavailableWhenHubIsNotListening()
    {
        var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        var unusedPort = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        var provider = new FixedEndpointProvider(new Uri($"https://127.0.0.1:{unusedPort}/"));
        var client = new HubHealthClient(provider, HubPinnedCertificate.Sha256, TimeSpan.FromSeconds(1));

        var result = await client.CheckAsync(CancellationToken.None);

        Assert.Equal(HubHealthStatus.Unavailable, result.Status);
    }

    [Theory]
    [InlineData(500, "{\"code\":\"internal_error\",\"message\":\"Error\",\"action\":\"Reintenta\",\"traceId\":\"1\"}", "2026-12-19T10:30:00.000Z")]
    [InlineData(200, "not-json", "2026-12-19T10:30:00.000Z")]
    [InlineData(200, "{\"status\":\"degraded\",\"serverTimeUtc\":\"2026-12-19T10:30:00.000Z\"}", "2026-12-19T10:30:00.000Z")]
    [InlineData(200, "{\"status\":\"ok\",\"serverTimeUtc\":\"2026-12-19T10:30:00.000Z\"}", null)]
    [InlineData(200, "{\"status\":\"ok\",\"serverTimeUtc\":\"2026-12-19T10:30:00.000Z\"}", "2026-12-19T10:31:00.000Z")]
    public async Task CheckAsyncReturnsUnexpectedResponseForInvalidPayloads(int statusCode, string body, string? header)
    {
        var handler = new StubHttpMessageHandler((_, _) =>
        {
            var response = new HttpResponseMessage((HttpStatusCode)statusCode)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };
            if (header is not null)
            {
                response.Headers.Add("X-Server-Time", header);
            }

            return Task.FromResult(response);
        });
        var provider = new FixedEndpointProvider(new Uri("https://hub.example/"));
        var client = new HubHealthClient(provider, HubPinnedCertificate.Sha256, TimeSpan.FromSeconds(2), handler);

        var result = await client.CheckAsync(CancellationToken.None);

        Assert.Equal(HubHealthStatus.UnexpectedResponse, result.Status);
        Assert.Equal(1, handler.Calls);
        Assert.Equal(HttpMethod.Get, handler.LastMethod);
        Assert.Equal("https://hub.example/api/v1/health", handler.LastRequestUri!.AbsoluteUri);
    }

    [Fact]
    public async Task CheckAsyncReturnsUnavailableWhenRequestTimesOut()
    {
        var handler = new StubHttpMessageHandler(async (_, cancellationToken) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        var provider = new FixedEndpointProvider(new Uri("https://hub.example/"));
        var client = new HubHealthClient(provider, HubPinnedCertificate.Sha256, TimeSpan.FromMilliseconds(100), handler);

        var result = await client.CheckAsync(CancellationToken.None);

        Assert.Equal(HubHealthStatus.Unavailable, result.Status);
    }
}
