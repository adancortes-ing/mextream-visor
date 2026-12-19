using System.Globalization;
using Microsoft.Extensions.Primitives;

namespace MeXtream.Hub.Middleware;

public sealed class ServerTimeMiddleware
{
    private const string HeaderName = "X-Server-Time";
    private readonly RequestDelegate _next;
    private readonly TimeProvider _timeProvider;

    public ServerTimeMiddleware(RequestDelegate next, TimeProvider timeProvider)
    {
        _next = next;
        _timeProvider = timeProvider;
    }

    public Task InvokeAsync(HttpContext context)
    {
        if (!context.Response.Headers.ContainsKey(HeaderName))
        {
            var serverTimeUtc = _timeProvider.GetUtcNow().UtcDateTime
                .ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
            context.Response.Headers[HeaderName] = new StringValues(serverTimeUtc);
        }

        return _next(context);
    }
}
