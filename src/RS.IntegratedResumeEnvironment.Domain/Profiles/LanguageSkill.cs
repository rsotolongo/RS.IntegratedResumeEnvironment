namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// A spoken language and proficiency.
/// </summary>
public sealed record LanguageSkill(
    string Code,
    string Name,
    string? Proficiency);
