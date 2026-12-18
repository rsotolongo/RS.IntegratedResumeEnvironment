namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// A group of skill categories.
/// </summary>
public sealed record CategoryGroup(
    string Name,
    string? Description,
    IReadOnlyList<string> Categories);
