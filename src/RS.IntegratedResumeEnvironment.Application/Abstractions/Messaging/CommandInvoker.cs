using Microsoft.Extensions.DependencyInjection;
using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;

internal sealed class CommandInvoker<TRequest, TResponse> : IRequestInvoker<TResponse>
    where TRequest : ICommand<TResponse>
    where TResponse : IFailable<TResponse>
{
    public Task<TResponse> InvokeAsync(object request, IServiceProvider provider, CancellationToken ct)
    {
        if (request is not TRequest typed)
        {
            throw new ArgumentException($"Expected {typeof(TRequest).Name}.", nameof(request));
        }

        ICommandHandler<TRequest, TResponse> handler = provider.GetRequiredService<ICommandHandler<TRequest, TResponse>>();
        return Pipeline.RunAsync(provider, typed, handler.HandleAsync, ct);
    }
}
