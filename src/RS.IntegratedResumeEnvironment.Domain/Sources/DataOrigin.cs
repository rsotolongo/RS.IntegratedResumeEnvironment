namespace RS.IntegratedResumeEnvironment.Domain.Sources;

/// <summary>
/// Where loaded data came from.
/// </summary>
public enum DataOrigin
{
    /// <summary>
    /// Fetched from the live API.
    /// </summary>
    Live = 0,

    /// <summary>
    /// Read from the local fallback file.
    /// </summary>
    Local = 1,
}
