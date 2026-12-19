using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace MeXtream.Hub.Tests;

public sealed class HealthEndpointTests : IClassFixture<HubWebApplicationFactory>
{
    private readonly HubWebApplicationFactory _factory;

    public HealthEndpointTests(HubWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Health_ReturnsOkAndServerTime()
    {
        using var client = _factory.CreateClient();
        using var response = await client.GetAsync(new Uri("/api/v1/health", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.TryGetValues("X-Server-Time", out var headerValues));
        var header = Assert.Single(headerValues);
        Assert.True(DateTimeOffset.TryParse(header, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out _));

        var payload = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("ok", payload.GetProperty("status").GetString());
        var serverTime = payload.GetProperty("serverTimeUtc").GetString();
        Assert.False(string.IsNullOrWhiteSpace(serverTime));
        Assert.True(DateTimeOffset.TryParse(serverTime, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var bodyTime));
        Assert.Equal(header, serverTime);
        Assert.InRange(bodyTime, DateTimeOffset.UtcNow.AddMinutes(-1), DateTimeOffset.UtcNow.AddMinutes(1));
    }

    [Fact]
    public async Task UnknownRoute_ReturnsErrorEnvelope()
    {
        using var client = _factory.CreateClient();
        using var response = await client.GetAsync(new Uri("/api/v1/no-existe", UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        AssertErrorEnvelope(payload.RootElement, "not_found");
        Assert.True(response.Headers.Contains("X-Server-Time"));
    }

    [Fact]
    public async Task WrongMethod_ReturnsErrorEnvelope()
    {
        using var client = _factory.CreateClient();
        using var response = await client.PostAsync(new Uri("/api/v1/health", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        AssertErrorEnvelope(payload.RootElement, "method_not_allowed");
    }

    private static void AssertErrorEnvelope(JsonElement root, string expectedCode)
    {
        Assert.Equal(expectedCode, root.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("message").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("action").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("traceId").GetString()));
        Assert.Equal(4, root.EnumerateObject().Count());
    }
}
