using System.Collections.Concurrent;

namespace RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;

internal sealed class Sender(IServiceProvider provider) : ISender
{
    private static readonly ConcurrentDictionary<Type, object> Invokers = new();

    public Task<TResponse> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(command);
        return InvokerFor(command).InvokeAsync(command, provider, ct);
    }

    public Task<TResponse> SendAsync<TResponse>(IQuery<TResponse> query, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);
        return InvokerFor(query).InvokeAsync(query, provider, ct);
    }

    private static IRequestInvoker<TResponse> InvokerFor<TResponse>(ICommand<TResponse> command)
    {
        object invoker = Resolve(command.GetType(), typeof(CommandInvoker<,>), command.ResponseType);
        return invoker as IRequestInvoker<TResponse> ?? throw new InvalidOperationException("The invoker does not match the response type.");
    }

    private static IRequestInvoker<TResponse> InvokerFor<TResponse>(IQuery<TResponse> query)
    {
        object invoker = Resolve(query.GetType(), typeof(QueryInvoker<,>), query.ResponseType);
        return invoker as IRequestInvoker<TResponse> ?? throw new InvalidOperationException("The invoker does not match the response type.");
    }

    private static object Resolve(Type requestType, Type invokerDefinition, Type responseType)
    {
        return Invokers.GetOrAdd(
            requestType,
            static (type, arguments) => Activator.CreateInstance(arguments.Definition.MakeGenericType(type, arguments.ResponseType))!,
            (Definition: invokerDefinition, ResponseType: responseType));
    }
}
