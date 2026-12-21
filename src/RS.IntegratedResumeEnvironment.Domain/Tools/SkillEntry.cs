namespace RS.IntegratedResumeEnvironment.Domain.Tools;

/// <summary>
/// A skill of the skills catalog.
/// </summary>
/// <param name="Name">The skill name.</param>
/// <param name="Category">The category the skill belongs to.</param>
public sealed record SkillEntry(string Name, string Category);
