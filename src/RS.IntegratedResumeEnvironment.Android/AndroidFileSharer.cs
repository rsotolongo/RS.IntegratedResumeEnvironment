using RS.IntegratedResumeEnvironment.Components.Platform;

namespace RS.IntegratedResumeEnvironment.Android;

internal sealed class AndroidFileSharer : IFileSharer
{
    public Task ShareAsync(string path, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        return Share.Default.RequestAsync(new ShareFileRequest(Path.GetFileName(path), new ShareFile(path)));
    }
}
