namespace RS.IntegratedResumeEnvironment.Domain.Common;

/// <summary>
/// An expected failure with a stable code.
/// </summary>
/// <param name="Code">Stable namespaced code such as a dotted identifier.</param>
/// <param name="Description">Message safe to show to the user.</param>
/// <param name="Type">Category of the failure.</param>
public record Error(string Code, string Description, ErrorType Type);
