using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Domain.Terminal;

/// <summary>
/// Errors of the simulated terminal.
/// </summary>
public static class TerminalErrors
{
    /// <summary>
    /// Gets the error for an application without a runnable command.
    /// </summary>
    public static Error NothingToRun { get; } = new Error(
        "Terminal.NothingToRun",
        "The open application has no command to run.",
        ErrorType.NotFound);

    /// <summary>
    /// Creates the error for an unknown command.
    /// </summary>
    /// <param name="input">The typed text.</param>
    /// <returns>The error.</returns>
    public static Error CommandNotFound(string input)
    {
        return new Error("Terminal.CommandNotFound", $"Command not found: {input}", ErrorType.NotFound);
    }
}
