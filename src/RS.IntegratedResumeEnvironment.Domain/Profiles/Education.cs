namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// A period of study.
/// </summary>
public sealed record Education(
    string SchoolName,
    string? Degree,
    string? FieldOfStudy,
    string? Gpa,
    string? Thesis,
    string? Activities,
    int? StartYear,
    int? EndYear,
    IReadOnlyList<string> Details);
