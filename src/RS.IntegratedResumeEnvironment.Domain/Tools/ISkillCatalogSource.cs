using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Domain.Tools;

/// <summary>
/// Source of the skills catalog.
/// </summary>
public interface ISkillCatalogSource
{
    /// <summary>
    /// Loads the catalog.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The catalog, or the failure.</returns>
    Task<Result<SkillCatalog, Error>> GetAsync(CancellationToken ct);
}
