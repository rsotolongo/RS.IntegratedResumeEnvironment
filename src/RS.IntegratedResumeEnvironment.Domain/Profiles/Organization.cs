namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// An organization the owner belongs to.
/// </summary>
public sealed record Organization(
    string? Role,
    string Name,
    int? StartYear,
    int? EndYear);
