namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// A titled paragraph of the about section.
/// </summary>
public sealed record AboutEntry(
    string Kind,
    string Body);
