namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// An honor or award.
/// </summary>
public sealed record HonorAward(
    string Title,
    string? IssuerName,
    string? AssociatedWith,
    string? Description,
    string? IssuedOn);
