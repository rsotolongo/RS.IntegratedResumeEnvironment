using Microsoft.Extensions.DependencyInjection;

namespace RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;

internal static class Pipeline
{
    public static Task<TResponse> RunAsync<TRequest, TResponse>(
        IServiceProvider provider,
        TRequest request,
        Func<TRequest, CancellationToken, Task<TResponse>> handler,
        CancellationToken ct)
        where TRequest : notnull
    {
        HandlerDelegate<TResponse> next = token => handler(request, token);
        foreach (IPipelineBehavior<TRequest, TResponse> behavior in provider.GetServices<IPipelineBehavior<TRequest, TResponse>>().Reverse())
        {
            HandlerDelegate<TResponse> inner = next;
            next = token => behavior.HandleAsync(request, inner, token);
        }

        return next(ct);
    }
}
