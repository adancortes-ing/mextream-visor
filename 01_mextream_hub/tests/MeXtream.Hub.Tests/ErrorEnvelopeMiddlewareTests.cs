using System.Text.Json;
using MeXtream.Hub.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace MeXtream.Hub.Tests;

public sealed class ErrorEnvelopeMiddlewareTests
{
    [Fact]
    public async Task UnexpectedException_ReturnsSanitizedInternalErrorEnvelope()
    {
        var middleware = new ErrorEnvelopeMiddleware(
            _ => throw new InvalidOperationException("detalle tecnico que no debe salir"),
            NullLogger<ErrorEnvelopeMiddleware>.Instance);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        context.Response.Body.Position = 0;
        using var document = await JsonDocument.ParseAsync(context.Response.Body);
        var root = document.RootElement;
        Assert.Equal("internal_error", root.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("message").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("action").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("traceId").GetString()));
        Assert.Equal(4, root.EnumerateObject().Count());
        var raw = root.GetRawText();
        Assert.DoesNotContain("detalle tecnico", raw, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("InvalidOperationException", raw, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task PassThroughResponse_AddsServerTimeHeader()
    {
        var middleware = new ServerTimeMiddleware(
            context =>
            {
                context.Response.StatusCode = StatusCodes.Status200OK;
                return context.Response.WriteAsync("ok");
            },
            TimeProvider.System);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);
        await context.Response.StartAsync();

        Assert.True(context.Response.Headers.ContainsKey("X-Server-Time"));
        Assert.False(string.IsNullOrWhiteSpace(context.Response.Headers["X-Server-Time"].ToString()));
    }
}
