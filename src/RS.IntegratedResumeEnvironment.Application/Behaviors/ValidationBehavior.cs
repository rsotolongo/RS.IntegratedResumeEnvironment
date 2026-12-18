using FluentValidation;
using FluentValidation.Results;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Application.Behaviors;

internal sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : IFailable<TResponse>
{
    public Task<TResponse> HandleAsync(TRequest request, HandlerDelegate<TResponse> next, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(next);
        return ValidateThenHandleAsync(request, next, ct);
    }

    private async Task<TResponse> ValidateThenHandleAsync(TRequest request, HandlerDelegate<TResponse> next, CancellationToken ct)
    {
        List<ValidationFailure> failures = [];
        foreach (IValidator<TRequest> validator in validators)
        {
            ValidationResult result = await validator.ValidateAsync(request, ct).ConfigureAwait(false);
            failures.AddRange(result.Errors);
        }

        if (failures is [])
        {
            return await next(ct).ConfigureAwait(false);
        }

        var grouped = failures
            .GroupBy(static failure => failure.PropertyName, StringComparer.Ordinal)
            .ToDictionary(static group => group.Key, static group => group.Select(static failure => failure.ErrorMessage).ToArray(), StringComparer.Ordinal);
        return TResponse.Failure(new InvalidRequestError(grouped));
    }
}
