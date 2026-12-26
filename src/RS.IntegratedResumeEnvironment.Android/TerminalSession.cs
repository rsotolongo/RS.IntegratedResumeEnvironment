using RS.IntegratedResumeEnvironment.Tui.Hosting;
using RS.IntegratedResumeEnvironment.Tui.Platform;

namespace RS.IntegratedResumeEnvironment.Android;

// One run of the program: copies the bundled data, then starts it on the first size the screen reports.
internal sealed class TerminalSession(IServiceProvider services)
{
    private bool _started;

    public HostedTerminal Terminal { get; } = new(services, new AndroidPlatform(), AppPaths.Exports);

    public async Task ShowOnAsync(int columns, int rows)
    {
        if (_started)
        {
            Terminal.Resize(columns, rows);
            return;
        }

        _started = true;
        string version = $"{AppInfo.Current.VersionString}+{AppInfo.Current.BuildString}";
        await BundledData.InstallAsync(FileSystem.OpenAppPackageFileAsync, AppPaths.Data, version, CancellationToken.None).ConfigureAwait(true);
        Directory.CreateDirectory(AppPaths.Exports);
        Terminal.Start(columns, rows);
    }
}
