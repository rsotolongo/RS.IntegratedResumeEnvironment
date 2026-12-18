namespace RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;

internal interface IQueryHandler<in TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    Task<TResponse> HandleAsync(TQuery query, CancellationToken ct);
}
