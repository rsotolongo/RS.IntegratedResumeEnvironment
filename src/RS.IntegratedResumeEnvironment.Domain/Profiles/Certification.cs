namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// A professional certification.
/// </summary>
public sealed record Certification(
    string Name,
    string? IssuerName,
    string? IssuedOn,
    string? ExpiresOn,
    string? CredentialId);
