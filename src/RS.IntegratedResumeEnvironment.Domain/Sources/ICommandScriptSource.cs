using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Domain.Sources;

/// <summary>
/// Source of the scripted terminal commands.
/// </summary>
public interface ICommandScriptSource
{
    /// <summary>
    /// Loads the scripts.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The scripts, or the failure.</returns>
    Task<Result<IReadOnlyList<ApplicationScript>, Error>> GetAsync(CancellationToken ct);
}
