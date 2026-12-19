namespace MeXtream.Windows.ViewModels;

public enum HubConnectionState
{
    Checking,
    Connected,
    Unavailable,
    CertificateMismatch,
    UnexpectedResponse,
    NotConfigured
}
