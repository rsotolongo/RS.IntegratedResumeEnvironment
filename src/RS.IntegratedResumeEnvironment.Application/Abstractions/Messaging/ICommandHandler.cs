namespace RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;

internal interface ICommandHandler<in TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    Task<TResponse> HandleAsync(TCommand command, CancellationToken ct);
}
