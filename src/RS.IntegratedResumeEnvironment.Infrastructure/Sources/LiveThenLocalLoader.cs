using Microsoft.Extensions.Logging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Infrastructure.Local;
using RS.IntegratedResumeEnvironment.Infrastructure.Logging;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Sources;

internal sealed class LiveThenLocalLoader(ILogger<LiveThenLocalLoader> logger)
{
    public async Task<Result<Sourced<T>, Error>> LoadAsync<T>(
        string what,
        string localFile,
        Func<CancellationToken, Task<T>> live,
        Func<CancellationToken, Task<T>> local,
        CancellationToken ct)
    {
        Sourced<T>? loaded = await TryLiveAsync(live, what, ct).ConfigureAwait(false);
        loaded ??= await TryLocalAsync(local, what, localFile, ct).ConfigureAwait(false);
        if (loaded is null)
        {
            return SourceErrors.Unavailable(what, localFile);
        }

        logger.Loaded(what, loaded.Origin);
        return loaded;
    }

    private async Task<Sourced<T>?> TryLiveAsync<T>(Func<CancellationToken, Task<T>> load, string what, CancellationToken ct)
    {
        try
        {
            return new Sourced<T>(await load(ct).ConfigureAwait(false), DataOrigin.Live);
        }
        catch (Exception exception) when (!ct.IsCancellationRequested && ExpectedFailures.IsLive(exception))
        {
            logger.LiveFailed(exception, what);
            return null;
        }
    }

    private async Task<Sourced<T>?> TryLocalAsync<T>(Func<CancellationToken, Task<T>> load, string what, string file, CancellationToken ct)
    {
        try
        {
            return new Sourced<T>(await load(ct).ConfigureAwait(false), DataOrigin.Local);
        }
        catch (Exception exception) when (!ct.IsCancellationRequested && ExpectedFailures.IsLocal(exception))
        {
            logger.LocalFailed(exception, file, what);
            return null;
        }
    }
}
