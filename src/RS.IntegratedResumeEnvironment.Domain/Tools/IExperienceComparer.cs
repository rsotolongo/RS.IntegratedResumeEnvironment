using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Domain.Tools;

/// <summary>
/// Finds the stored experience closest to a job description.
/// </summary>
public interface IExperienceComparer
{
    /// <summary>
    /// Compares the job description with the stored experiences.
    /// </summary>
    /// <param name="jobDescription">The job description.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The best match, or the failure.</returns>
    Task<Result<ExperienceMatch, Error>> CompareAsync(string jobDescription, CancellationToken ct);
}
