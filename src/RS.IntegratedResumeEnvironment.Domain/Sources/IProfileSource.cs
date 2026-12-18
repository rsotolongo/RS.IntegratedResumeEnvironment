using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Profiles;

namespace RS.IntegratedResumeEnvironment.Domain.Sources;

/// <summary>
/// Source of the profile.
/// </summary>
public interface IProfileSource
{
    /// <summary>
    /// Loads the profile.
    /// </summary>
    /// <param name="locale">The language.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The profile and its origin, or the failure.</returns>
    Task<Result<Sourced<Profile>, Error>> GetAsync(Locale locale, CancellationToken ct);
}
