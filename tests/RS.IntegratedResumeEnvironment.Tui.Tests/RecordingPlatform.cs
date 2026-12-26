using RS.IntegratedResumeEnvironment.Tui.Hosting;

namespace RS.IntegratedResumeEnvironment.Tui.Tests;

internal sealed class RecordingPlatform : IHostPlatform
{
    public List<string> Files { get; } = [];

    public List<string> Copies { get; } = [];

    public List<Uri> Links { get; } = [];

    public string? Exported(string path)
    {
        Files.Add(path);
        return null;
    }

    public void Copy(string text)
    {
        Copies.Add(text);
    }

    public void Open(Uri url)
    {
        Links.Add(url);
    }
}
