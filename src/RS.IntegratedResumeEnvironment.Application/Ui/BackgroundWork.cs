using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using RS.IntegratedResumeEnvironment.Application.Behaviors;

namespace RS.IntegratedResumeEnvironment.Application.Ui;

internal sealed class BackgroundWork(ILogger<BackgroundWork> logger) : IAsyncDisposable
{
    private readonly CancellationTokenSource _cancellation = new();
    private readonly ConcurrentDictionary<Task, byte> _tracked = new();
    private bool _disposed;

    public void Start(Func<CancellationToken, Task> work)
    {
        ArgumentNullException.ThrowIfNull(work);
        Task task = work(_cancellation.Token);
        Task tracker = task.ContinueWith(Complete, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
        _tracked[tracker] = 0;
    }

    public async ValueTask DisposeAsync()
    {
        if (!_disposed)
        {
            _disposed = true;
            await _cancellation.CancelAsync().ConfigureAwait(false);
            await Task.WhenAll(_tracked.Keys).ConfigureAwait(false);
            _cancellation.Dispose();
        }
    }

    private void Complete(Task finished)
    {
        if (finished.Exception is not { } exception)
        {
            return;
        }

        logger.BackgroundWorkFailed(exception.GetBaseException());
    }
}
