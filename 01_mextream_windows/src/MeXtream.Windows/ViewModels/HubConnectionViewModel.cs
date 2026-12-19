using MeXtream.Windows.Infrastructure;
using MeXtream.Windows.Resources;
using MeXtream.Windows.Services;

namespace MeXtream.Windows.ViewModels;

/// <summary>
/// Presenta el estado de conexión con el Hub y permite reintentar la comprobación.
/// </summary>
public sealed class HubConnectionViewModel : ViewModelBase
{
    private readonly IHubHealthClient _client;
    private CancellationTokenSource? _activeCheck;
    private HubConnectionState _state;
    private string _title;
    private string _message;
    private bool _showRetry;

    public HubConnectionViewModel(IHubHealthClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _state = HubConnectionState.Checking;
        _title = Strings.HubCheckingTitle;
        _message = Strings.HubCheckingDetail;
        RetryCommand = new AsyncRelayCommand(CheckAsync);
    }

    public HubConnectionState State => _state;

    public string Title => _title;

    public string Message => _message;

    public bool ShowRetry => _showRetry;

    public AsyncRelayCommand RetryCommand { get; }

    public async Task CheckAsync()
    {
        var current = new CancellationTokenSource();
        var previous = _activeCheck;
        _activeCheck = current;
        previous?.Cancel();
        ApplyState(HubConnectionState.Checking, Strings.HubCheckingTitle, Strings.HubCheckingDetail, false);

        try
        {
            var result = await _client.CheckAsync(current.Token);
            if (!current.IsCancellationRequested)
            {
                ApplyResult(result);
            }
        }
        catch (OperationCanceledException)
        {
            // Un reintento más reciente reemplazó esta comprobación.
        }
        catch
        {
            if (!current.IsCancellationRequested)
            {
                ApplyState(
                    HubConnectionState.Unavailable,
                    Strings.HubUnavailableTitle,
                    Strings.HubUnavailableAction,
                    true);
            }
        }
        finally
        {
            if (ReferenceEquals(_activeCheck, current))
            {
                _activeCheck = null;
            }

            current.Dispose();
        }
    }

    private void ApplyResult(HubHealthResult result)
    {
        switch (result.Status)
        {
            case HubHealthStatus.Healthy:
                ApplyState(HubConnectionState.Connected, Strings.HubConnectedTitle, Strings.HubConnectedDetail, false);
                break;
            case HubHealthStatus.NotConfigured:
                ApplyState(
                    HubConnectionState.NotConfigured,
                    Strings.HubNotConfiguredTitle,
                    Strings.HubNotConfiguredAction,
                    true);
                break;
            case HubHealthStatus.CertificateMismatch:
                ApplyState(
                    HubConnectionState.CertificateMismatch,
                    Strings.HubCertificateTitle,
                    Strings.HubCertificateAction,
                    true);
                break;
            case HubHealthStatus.UnexpectedResponse:
                ApplyState(
                    HubConnectionState.UnexpectedResponse,
                    Strings.HubResponseTitle,
                    Strings.HubResponseAction,
                    true);
                break;
            default:
                ApplyState(
                    HubConnectionState.Unavailable,
                    Strings.HubUnavailableTitle,
                    Strings.HubUnavailableAction,
                    true);
                break;
        }
    }

    private void ApplyState(HubConnectionState state, string title, string message, bool showRetry)
    {
        _state = state;
        _title = title;
        _message = message;
        _showRetry = showRetry;

        OnPropertyChanged(nameof(State));
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(Message));
        OnPropertyChanged(nameof(ShowRetry));
    }
}
