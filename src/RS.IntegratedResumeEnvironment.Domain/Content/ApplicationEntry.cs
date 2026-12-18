namespace RS.IntegratedResumeEnvironment.Domain.Content;

/// <summary>
/// An application whose source tree is browsable.
/// </summary>
public sealed record ApplicationEntry(
    string Name,
    FolderNode Root);
