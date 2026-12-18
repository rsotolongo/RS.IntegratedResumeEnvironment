namespace RS.IntegratedResumeEnvironment.Domain.Content;

/// <summary>
/// A folder of a source tree.
/// </summary>
/// <param name="Name">Folder name.</param>
/// <param name="Folders">Folders directly inside.</param>
/// <param name="Files">Files directly inside.</param>
public sealed record FolderNode(string Name, IReadOnlyList<FolderNode> Folders, IReadOnlyList<FileNode> Files)
{
    /// <summary>
    /// Finds a file below this folder.
    /// </summary>
    /// <param name="relativePath">Slash separated path starting under this folder.</param>
    /// <returns>The file, or <see langword="null"/> when there is none.</returns>
    public FileNode? FindFile(string relativePath)
    {
        ArgumentNullException.ThrowIfNull(relativePath);
        string[] segments = relativePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        FolderNode? folder = this;
        for (int index = 0; index < segments.Length - 1 && folder is not null; index++)
        {
            folder = folder.Folders.FirstOrDefault(child => string.Equals(child.Name, segments[index], StringComparison.Ordinal));
        }

        return segments is [] ? null : folder?.Files.FirstOrDefault(file => string.Equals(file.Name, segments[^1], StringComparison.Ordinal));
    }
}
