using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Domain.Content;

/// <summary>
/// Errors of the source content.
/// </summary>
public static class ContentErrors
{
    /// <summary>
    /// Creates the error for an unknown application.
    /// </summary>
    /// <param name="name">The application name.</param>
    /// <returns>The error.</returns>
    public static Error ApplicationNotFound(string name)
    {
        return new Error("Content.ApplicationNotFound", $"Application '{name}' was not found.", ErrorType.NotFound);
    }

    /// <summary>
    /// Creates the error for an unknown file.
    /// </summary>
    /// <param name="path">The file path.</param>
    /// <returns>The error.</returns>
    public static Error FileNotFound(string path)
    {
        return new Error("Content.FileNotFound", $"File '{path}' was not found.", ErrorType.NotFound);
    }
}
