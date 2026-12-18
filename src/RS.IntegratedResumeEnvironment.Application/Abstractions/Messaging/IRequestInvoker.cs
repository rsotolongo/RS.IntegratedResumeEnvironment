namespace RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;

internal interface IRequestInvoker<TResponse>
{
    Task<TResponse> InvokeAsync(object request, IServiceProvider provider, CancellationToken ct);
}
