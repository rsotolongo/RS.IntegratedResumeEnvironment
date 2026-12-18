namespace RS.IntegratedResumeEnvironment.Domain.Sources;

/// <summary>
/// A loaded value together with where it came from.
/// </summary>
public sealed record Sourced<T>(
    T Value,
    DataOrigin Origin);
