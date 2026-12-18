using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Domain.Sources;

/// <summary>
/// Errors of the data sources.
/// </summary>
public static class SourceErrors
{
    /// <summary>
    /// Creates the error for data that is unavailable live and locally.
    /// </summary>
    /// <param name="what">What could not be loaded.</param>
    /// <param name="file">The local file that could not be read.</param>
    /// <returns>The error.</returns>
    public static Error Unavailable(string what, string file)
    {
        return new Error("Source.Unavailable", $"{what} is unavailable: the live service failed and '{file}' could not be read.", ErrorType.Failure);
    }
}
