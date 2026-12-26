using Terminal.Gui.App;

namespace RS.IntegratedResumeEnvironment.Tui.Hosting;

internal sealed class HostedClipboard(IHostPlatform platform) : IClipboard
{
    public bool IsSupported => true;

    public string GetClipboardData()
    {
        return string.Empty;
    }

    public void SetClipboardData(string text)
    {
        platform.Copy(text);
    }

    public bool TryGetClipboardData(out string result)
    {
        result = string.Empty;
        return false;
    }

    public bool TrySetClipboardData(string text)
    {
        platform.Copy(text);
        return true;
    }
}
