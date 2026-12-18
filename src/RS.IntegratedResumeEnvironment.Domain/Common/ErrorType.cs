namespace RS.IntegratedResumeEnvironment.Domain.Common;

/// <summary>
/// Category of an expected failure.
/// </summary>
public enum ErrorType
{
    /// <summary>
    /// An unexpected failure of a dependency or the environment.
    /// </summary>
    Failure = 0,

    /// <summary>
    /// The request was invalid.
    /// </summary>
    Validation = 1,

    /// <summary>
    /// The requested item does not exist.
    /// </summary>
    NotFound = 2,

    /// <summary>
    /// The request conflicts with the current state.
    /// </summary>
    Conflict = 3,

    /// <summary>
    /// The caller is not authenticated.
    /// </summary>
    Unauthorized = 4,

    /// <summary>
    /// The caller is not allowed.
    /// </summary>
    Forbidden = 5,
}
