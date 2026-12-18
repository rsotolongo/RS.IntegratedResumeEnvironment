namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// A skill with its category.
/// </summary>
public sealed record ProfileSkill(
    string Name,
    string? Category,
    int Endorsements,
    bool Core);
