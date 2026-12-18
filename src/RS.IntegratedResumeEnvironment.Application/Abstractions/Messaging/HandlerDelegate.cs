namespace RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;

internal delegate Task<TResponse> HandlerDelegate<TResponse>(CancellationToken ct);
