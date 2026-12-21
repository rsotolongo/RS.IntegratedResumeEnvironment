namespace RS.IntegratedResumeEnvironment.Domain.Tools;

/// <summary>
/// The stored experience that best matches a job description.
/// </summary>
/// <param name="CompanyName">The company, or <see langword="null"/> when nothing matched.</param>
/// <param name="Score">The retrieval similarity.</param>
/// <param name="Highlights">The highlights of the matching experience.</param>
public sealed record ExperienceMatch(string? CompanyName, double Score, IReadOnlyList<string> Highlights);
