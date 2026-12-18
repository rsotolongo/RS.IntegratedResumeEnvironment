namespace RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;

internal interface IPipelineBehavior<in TRequest, TResponse>
    where TRequest : notnull
{
    Task<TResponse> HandleAsync(TRequest request, HandlerDelegate<TResponse> next, CancellationToken ct);
}
