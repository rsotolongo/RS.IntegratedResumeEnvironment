using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Content;

namespace RS.IntegratedResumeEnvironment.Domain.Sources;

/// <summary>
/// Source of the applications and their file trees.
/// </summary>
public interface IApplicationCatalog
{
    /// <summary>
    /// Loads the applications.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The applications and their origin, or the failure.</returns>
    Task<Result<Sourced<IReadOnlyList<ApplicationEntry>>, Error>> GetAsync(CancellationToken ct);
}
