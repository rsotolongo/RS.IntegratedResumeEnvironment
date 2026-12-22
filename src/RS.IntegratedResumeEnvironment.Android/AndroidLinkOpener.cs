using RS.IntegratedResumeEnvironment.Components.Platform;

namespace RS.IntegratedResumeEnvironment.Android;

internal sealed class AndroidLinkOpener : ILinkOpener
{
    public Task OpenAsync(Uri url)
    {
        return Launcher.Default.OpenAsync(url);
    }
}
