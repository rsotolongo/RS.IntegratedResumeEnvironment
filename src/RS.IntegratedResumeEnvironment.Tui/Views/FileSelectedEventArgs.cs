using RS.IntegratedResumeEnvironment.Domain.Content;

namespace RS.IntegratedResumeEnvironment.Tui.Views;

internal sealed class FileSelectedEventArgs(FileNode file) : EventArgs
{
    public FileNode File { get; } = file;
}
