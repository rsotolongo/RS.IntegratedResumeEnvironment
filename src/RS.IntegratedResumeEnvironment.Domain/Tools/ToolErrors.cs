using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Domain.Tools;

/// <summary>
/// Errors of the developer tools.
/// </summary>
public static class ToolErrors
{
    /// <summary>
    /// Creates the error for a service that could not be reached or answered with a failure.
    /// </summary>
    /// <param name="service">The service name.</param>
    /// <param name="reason">A client-safe reason.</param>
    /// <returns>The error.</returns>
    public static Error ServiceFailed(string service, string reason)
    {
        return new Error("Tools.ServiceFailed", $"{service}: {reason}", ErrorType.Failure);
    }
}
