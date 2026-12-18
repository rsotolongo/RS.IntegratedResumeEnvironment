namespace RS.IntegratedResumeEnvironment.Domain.Common;

/// <summary>
/// The value of a successful result that carries no data.
/// </summary>
public readonly record struct Unit
{
    /// <summary>
    /// The only value.
    /// </summary>
    public static readonly Unit Value;
}
