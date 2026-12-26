using Android.Content;
using RS.IntegratedResumeEnvironment.Tui.Hosting;

namespace RS.IntegratedResumeEnvironment.Android;

// Called from the terminal's thread; Android wants these on the main one.
internal sealed class AndroidPlatform : IHostPlatform
{
    public string? Exported(string path)
    {
        MainThread.BeginInvokeOnMainThread(() => _ = Share.Default.RequestAsync(new ShareFileRequest(Path.GetFileName(path), new ShareFile(path))));
        return null;
    }

    public void Copy(string text)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (global::Android.App.Application.Context.GetSystemService(Context.ClipboardService) is not ClipboardManager clipboard)
            {
                return;
            }

            clipboard.PrimaryClip = ClipData.NewPlainText("text", text);
        });
    }

    public void Open(Uri url)
    {
        MainThread.BeginInvokeOnMainThread(() => _ = Launcher.Default.OpenAsync(url));
    }
}
