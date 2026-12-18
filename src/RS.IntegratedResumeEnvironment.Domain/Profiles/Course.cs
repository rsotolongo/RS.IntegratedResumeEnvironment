namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// A completed course.
/// </summary>
public sealed record Course(
    string Name,
    string? AssociatedWith,
    string? CourseNumber);
