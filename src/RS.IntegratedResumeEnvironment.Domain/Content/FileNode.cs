namespace RS.IntegratedResumeEnvironment.Domain.Content;

/// <summary>
/// A source file.
/// </summary>
/// <param name="Name">File name with extension.</param>
/// <param name="Lines">Content lines, as stored (indentation is rebuilt for display).</param>
public sealed record FileNode(string Name, IReadOnlyList<string> Lines);
