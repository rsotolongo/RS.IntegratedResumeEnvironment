namespace RS.IntegratedResumeEnvironment.Domain.Tools;

/// <summary>
/// The categories and skills offered by the skills catalog.
/// </summary>
/// <param name="Categories">The category names.</param>
/// <param name="Skills">The skills.</param>
public sealed record SkillCatalog(IReadOnlyList<string> Categories, IReadOnlyList<SkillEntry> Skills);
