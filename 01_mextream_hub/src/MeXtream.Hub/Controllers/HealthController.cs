using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MeXtream.Hub.Controllers;

[ApiController]
[AllowAnonymous]
public sealed class HealthController : ControllerBase
{
    private readonly TimeProvider _timeProvider;

    public HealthController(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    [HttpGet("/api/v1/health")]
    public ActionResult<HealthResponse> Get()
    {
        var serverTimeUtc = _timeProvider.GetUtcNow().UtcDateTime
            .ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
        Response.Headers["X-Server-Time"] = serverTimeUtc;
        return Ok(new HealthResponse("ok", serverTimeUtc));
    }
}

public sealed record HealthResponse(string Status, string ServerTimeUtc);
