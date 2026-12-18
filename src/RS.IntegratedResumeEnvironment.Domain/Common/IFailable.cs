namespace RS.IntegratedResumeEnvironment.Domain.Common;

/// <summary>
/// A result type that can be built from an <see cref="Error"/>.
/// </summary>
/// <typeparam name="TSelf">The implementing type.</typeparam>
public interface IFailable<TSelf>
    where TSelf : IFailable<TSelf>
{
    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    bool IsSuccess { get; }

    /// <summary>
    /// Creates a failed instance.
    /// </summary>
    /// <param name="error">The failure.</param>
    /// <returns>The failed instance.</returns>
    static abstract TSelf Failure(Error error);
}
