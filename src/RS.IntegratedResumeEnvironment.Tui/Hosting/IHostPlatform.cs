namespace RS.IntegratedResumeEnvironment.Tui.Hosting;

/// <summary>
/// What the host does for the terminal screens. The members are called from the terminal's thread.
/// </summary>
public interface IHostPlatform
{
    /// <summary>
    /// Takes a downloaded file.
    /// </summary>
    /// <param name="path">The file.</param>
    /// <returns>A message to show, or null when the host has handled the file.</returns>
    string? Exported(string path);

    /// <summary>
    /// Puts text on the clipboard.
    /// </summary>
    /// <param name="text">The text.</param>
    void Copy(string text);

    /// <summary>
    /// Opens a link.
    /// </summary>
    /// <param name="url">The link.</param>
    void Open(Uri url);
}
