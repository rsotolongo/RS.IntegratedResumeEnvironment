namespace RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;

internal interface ISender
{
    Task<TResponse> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken ct);

    Task<TResponse> SendAsync<TResponse>(IQuery<TResponse> query, CancellationToken ct);
}
