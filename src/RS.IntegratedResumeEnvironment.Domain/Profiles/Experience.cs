namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// A position held at a company.
/// </summary>
public sealed record Experience(
    string CompanyName,
    string Title,
    string? Location,
    string? Summary,
    string StartDate,
    string? EndDate,
    string? Type,
    IReadOnlyList<string> Highlights,
    IReadOnlyList<string> Technologies);
