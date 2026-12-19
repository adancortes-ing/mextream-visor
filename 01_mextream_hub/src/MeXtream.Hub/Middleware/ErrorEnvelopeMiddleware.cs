using System.Text.Json;
using Microsoft.Extensions.Primitives;

namespace MeXtream.Hub.Middleware;

public sealed record ErrorEnvelope(string Code, string Message, string Action, string TraceId);

public sealed class ErrorEnvelopeMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorEnvelopeMiddleware> _logger;

    public ErrorEnvelopeMiddleware(RequestDelegate next, ILogger<ErrorEnvelopeMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
            if (!context.Response.HasStarted && context.Response.StatusCode >= 400 && HasEmptyBody(context.Response))
            {
                var (code, message, action) = MapStatusCode(context.Response.StatusCode);
                await WriteEnvelopeAsync(context, context.Response.StatusCode, code, message, action);
            }
        }
        catch (Exception exception)
        {
            var traceId = GetTraceId(context);
            _logger.LogError(
                "Error no controlado ({ExceptionType}) traceId={TraceId}",
                exception.GetType().Name,
                traceId);

            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await WriteEnvelopeAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "internal_error",
                "No se pudo completar la solicitud.",
                "Reintenta en unos instantes; si el problema continua, revisa el registro del servidor.");
        }
    }

    private static bool HasEmptyBody(HttpResponse response)
    {
        return response.ContentLength is null or 0 && string.IsNullOrEmpty(response.ContentType);
    }

    private static (string Code, string Message, string Action) MapStatusCode(int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status400BadRequest => (
                "bad_request",
                "La solicitud no es valida.",
                "Revisa los datos enviados e intenta de nuevo."),
            StatusCodes.Status401Unauthorized => (
                "unauthorized",
                "La solicitud requiere autenticacion.",
                "Inicia sesion o envia un token valido."),
            StatusCodes.Status403Forbidden => (
                "forbidden",
                "No tienes permiso para realizar esta accion.",
                "Solicita acceso al administrador del Hub."),
            StatusCodes.Status404NotFound => (
                "not_found",
                "El recurso solicitado no existe.",
                "Verifica la direccion de la API."),
            StatusCodes.Status405MethodNotAllowed => (
                "method_not_allowed",
                "El metodo HTTP no esta permitido para esta ruta.",
                "Usa el metodo HTTP correcto para este recurso."),
            StatusCodes.Status415UnsupportedMediaType => (
                "unsupported_media_type",
                "El formato del contenido no es compatible.",
                "Envia el contenido en JSON."),
            _ => (
                "http_error",
                "No se pudo completar la solicitud.",
                "Revisa la solicitud e intenta de nuevo.")
        };
    }

    private static async Task WriteEnvelopeAsync(
        HttpContext context,
        int statusCode,
        string code,
        string message,
        string action)
    {
        var envelope = new ErrorEnvelope(code, message, action, GetTraceId(context));
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.Headers["X-Server-Time"] = new StringValues(
            DateTimeOffset.UtcNow.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", System.Globalization.CultureInfo.InvariantCulture));
        await context.Response.WriteAsync(JsonSerializer.Serialize(envelope, SerializerOptions), context.RequestAborted);
    }

    private static string GetTraceId(HttpContext context)
    {
        return System.Diagnostics.Activity.Current?.Id ?? context.TraceIdentifier;
    }
}
