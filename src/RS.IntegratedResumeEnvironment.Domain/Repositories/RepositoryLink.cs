namespace RS.IntegratedResumeEnvironment.Domain.Repositories;

/// <summary>
/// A public source repository of the profile owner.
/// </summary>
public sealed record RepositoryLink(
    string Name,
    Uri Url,
    Uri? Screenshot);
