using MeXtream.Windows.Resources;
using MeXtream.Windows.Services;
using MeXtream.Windows.ViewModels;
using Xunit;

namespace MeXtream.Windows.Tests;

public sealed class HubConnectionViewModelTests
{
    private sealed class QueueHealthClient : IHubHealthClient
    {
        private readonly Queue<Func<CancellationToken, Task<HubHealthResult>>> _responses;

        public QueueHealthClient(params HubHealthResult[] results)
            : this(results.Select(result => (Func<CancellationToken, Task<HubHealthResult>>)(_ => Task.FromResult(result))).ToArray())
        {
        }

        public QueueHealthClient(params Func<CancellationToken, Task<HubHealthResult>>[] responses)
        {
            _responses = new Queue<Func<CancellationToken, Task<HubHealthResult>>>(responses);
        }

        public int Calls { get; private set; }

        public Task<HubHealthResult> CheckAsync(CancellationToken cancellationToken)
        {
            Calls++;
            return _responses.Dequeue()(cancellationToken);
        }
    }

    [Fact]
    public async Task CheckAsyncShowsConnectedWhenHubRespondsHealthy()
    {
        var client = new QueueHealthClient(new HubHealthResult(HubHealthStatus.Healthy, DateTimeOffset.UtcNow));
        var viewModel = new HubConnectionViewModel(client);

        await viewModel.CheckAsync();

        Assert.Equal(HubConnectionState.Connected, viewModel.State);
        Assert.False(viewModel.ShowRetry);
        Assert.Equal(Strings.HubConnectedTitle, viewModel.Title);
        Assert.Equal(Strings.HubConnectedDetail, viewModel.Message);
    }

    [Fact]
    public async Task CheckAsyncStartsInCheckingStateUntilResponseArrives()
    {
        var response = new TaskCompletionSource<HubHealthResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        var client = new QueueHealthClient(_ => response.Task);
        var viewModel = new HubConnectionViewModel(client);

        var check = viewModel.CheckAsync();

        Assert.Equal(HubConnectionState.Checking, viewModel.State);
        Assert.False(viewModel.ShowRetry);
        Assert.Equal(Strings.HubCheckingTitle, viewModel.Title);

        response.SetResult(new HubHealthResult(HubHealthStatus.Healthy, DateTimeOffset.UtcNow));
        await check;
        Assert.Equal(HubConnectionState.Connected, viewModel.State);
    }

    [Theory]
    [InlineData(HubHealthStatus.Unavailable, HubConnectionState.Unavailable, "HubUnavailableTitle", "HubUnavailableAction")]
    [InlineData(HubHealthStatus.CertificateMismatch, HubConnectionState.CertificateMismatch, "HubCertificateTitle", "HubCertificateAction")]
    [InlineData(HubHealthStatus.UnexpectedResponse, HubConnectionState.UnexpectedResponse, "HubResponseTitle", "HubResponseAction")]
    [InlineData(HubHealthStatus.NotConfigured, HubConnectionState.NotConfigured, "HubNotConfiguredTitle", "HubNotConfiguredAction")]
    public async Task CheckAsyncExplainsErrorsWithActionAndRetry(
        HubHealthStatus healthStatus,
        HubConnectionState expectedState,
        string expectedTitleKey,
        string expectedActionKey)
    {
        var client = new QueueHealthClient(new HubHealthResult(healthStatus, null));
        var viewModel = new HubConnectionViewModel(client);

        await viewModel.CheckAsync();

        Assert.Equal(expectedState, viewModel.State);
        Assert.True(viewModel.ShowRetry);
        Assert.Equal(ReadString(expectedTitleKey), viewModel.Title);
        Assert.Equal(ReadString(expectedActionKey), viewModel.Message);
        Assert.True(viewModel.RetryCommand.CanExecute(null));
    }

    [Fact]
    public async Task RetryCommandRepeatsTheCheckAndCanRecover()
    {
        var client = new QueueHealthClient(
            new HubHealthResult(HubHealthStatus.Unavailable, null),
            new HubHealthResult(HubHealthStatus.Healthy, DateTimeOffset.UtcNow));
        var viewModel = new HubConnectionViewModel(client);

        await viewModel.CheckAsync();
        Assert.Equal(HubConnectionState.Unavailable, viewModel.State);

        await viewModel.RetryCommand.ExecuteAsync();

        Assert.Equal(2, client.Calls);
        Assert.Equal(HubConnectionState.Connected, viewModel.State);
        Assert.False(viewModel.ShowRetry);
    }

    [Fact]
    public async Task NewerCheckCancelsPreviousOneAndKeepsLatestResult()
    {
        var firstStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var client = new QueueHealthClient(
            async cancellationToken =>
            {
                firstStarted.SetResult();
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
                return new HubHealthResult(HubHealthStatus.Unavailable, null);
            },
            _ => Task.FromResult(new HubHealthResult(HubHealthStatus.Healthy, DateTimeOffset.UtcNow)));
        var viewModel = new HubConnectionViewModel(client);

        var first = viewModel.CheckAsync();
        await firstStarted.Task;
        var second = viewModel.CheckAsync();
        await Task.WhenAll(first, second);

        Assert.Equal(2, client.Calls);
        Assert.Equal(HubConnectionState.Connected, viewModel.State);
    }

    private static string ReadString(string key)
    {
        return key switch
        {
            "HubUnavailableTitle" => Strings.HubUnavailableTitle,
            "HubUnavailableAction" => Strings.HubUnavailableAction,
            "HubCertificateTitle" => Strings.HubCertificateTitle,
            "HubCertificateAction" => Strings.HubCertificateAction,
            "HubResponseTitle" => Strings.HubResponseTitle,
            "HubResponseAction" => Strings.HubResponseAction,
            "HubNotConfiguredTitle" => Strings.HubNotConfiguredTitle,
            "HubNotConfiguredAction" => Strings.HubNotConfiguredAction,
            _ => throw new ArgumentOutOfRangeException(nameof(key))
        };
    }
}
