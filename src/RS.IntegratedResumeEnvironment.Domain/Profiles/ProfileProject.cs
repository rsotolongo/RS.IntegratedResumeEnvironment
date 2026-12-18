namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// A project listed in the profile.
/// </summary>
public sealed record ProfileProject(
    string Name,
    string? AssociatedWith,
    string? Role,
    string? Description,
    string? ContributorsNote,
    string? StartDate,
    string? EndDate,
    int? TeamSize);
