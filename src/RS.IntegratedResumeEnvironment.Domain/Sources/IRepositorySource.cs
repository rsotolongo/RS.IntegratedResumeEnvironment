using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Repositories;

namespace RS.IntegratedResumeEnvironment.Domain.Sources;

/// <summary>
/// Source of the public repositories.
/// </summary>
public interface IRepositorySource
{
    /// <summary>
    /// Loads the repositories.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The repositories and their origin, or the failure.</returns>
    Task<Result<Sourced<IReadOnlyList<RepositoryLink>>, Error>> GetAsync(CancellationToken ct);
}
