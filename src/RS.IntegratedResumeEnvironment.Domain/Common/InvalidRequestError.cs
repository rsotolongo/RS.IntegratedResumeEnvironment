namespace RS.IntegratedResumeEnvironment.Domain.Common;

/// <summary>
/// A failed validation with the messages grouped by member.
/// </summary>
/// <param name="Errors">Messages keyed by the validated member name.</param>
public sealed record InvalidRequestError(IReadOnlyDictionary<string, string[]> Errors)
    : Error("Validation.Failed", "One or more validation errors occurred.", ErrorType.Validation);
