namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// A named group of skills.
/// </summary>
public sealed record SkillCategory(
    string Slug,
    string Name,
    string? Description);
