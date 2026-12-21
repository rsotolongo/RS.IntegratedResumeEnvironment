using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Domain.Tools;

/// <summary>
/// Writes a resume summary for a list of skills.
/// </summary>
public interface ISkillSummarizer
{
    /// <summary>
    /// Summarizes the skills.
    /// </summary>
    /// <param name="skills">The skill names.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The summary, or the failure.</returns>
    Task<Result<string, Error>> SummarizeAsync(IReadOnlyList<string> skills, CancellationToken ct);
}
