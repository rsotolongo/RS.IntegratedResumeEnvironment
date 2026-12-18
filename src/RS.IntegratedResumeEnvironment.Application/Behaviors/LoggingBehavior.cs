using Microsoft.Extensions.Logging;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Application.Behaviors;

internal sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger, TimeProvider time)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : IFailable<TResponse>
{
    public Task<TResponse> HandleAsync(TRequest request, HandlerDelegate<TResponse> next, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(next);
        return MeasureAsync(next, ct);
    }

    private async Task<TResponse> MeasureAsync(HandlerDelegate<TResponse> next, CancellationToken ct)
    {
        long started = time.GetTimestamp();
        TResponse response = await next(ct).ConfigureAwait(false);
        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.Handled(typeof(TRequest).Name, response.IsSuccess, time.GetElapsedTime(started).TotalMilliseconds);
        }

        return response;
    }
}
