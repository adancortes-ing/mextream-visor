namespace MeXtream.Windows.Services;

public enum HubHealthStatus
{
    Healthy,
    NotConfigured,
    Unavailable,
    CertificateMismatch,
    UnexpectedResponse
}

public sealed record HubHealthResult(HubHealthStatus Status, DateTimeOffset? ServerTimeUtc);

public interface IHubHealthClient
{
    Task<HubHealthResult> CheckAsync(CancellationToken cancellationToken);
}
