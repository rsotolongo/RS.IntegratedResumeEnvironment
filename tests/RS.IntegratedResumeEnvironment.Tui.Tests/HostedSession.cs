using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RS.IntegratedResumeEnvironment.Infrastructure;
using RS.IntegratedResumeEnvironment.Tui.Hosting;

namespace RS.IntegratedResumeEnvironment.Tui.Tests;

// A hosted terminal over the bundled data; the live services point at a closed port.
internal sealed class HostedSession : IAsyncDisposable
{
    private const string _closed = "http://127.0.0.1:1/";
    private readonly ServiceProvider _services;
    private readonly DirectoryInfo _exports = Directory.CreateTempSubdirectory();

    private HostedSession()
    {
        string[] addresses = ["Content", "Profile", "Repositories", "SkillsCatalog", "SkillsSummarizer", "ExperienceComparer"];
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
            [
                .. addresses.Select(static name => new KeyValuePair<string, string?>($"Api:{name}BaseAddress", _closed)),
                new KeyValuePair<string, string?>("Api:ProfileSlug", "rsotolongo"),
                new KeyValuePair<string, string?>("Data:Directory", Path.Combine(AppContext.BaseDirectory, "data")),
            ])
            .Build();
        ServiceCollection services = new();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging();
        services.AddTui();
        services.AddInfrastructure(configuration);
        _services = services.BuildServiceProvider();
        Terminal = new HostedTerminal(_services, Platform, _exports.FullName);
        Terminal.KeyboardRequested += (_, _) => KeyboardRequests++;
        Terminal.Exited += (_, _) => Ended = true;
    }

    public HostedTerminal Terminal { get; }

    public RecordingPlatform Platform { get; } = new();

    public int KeyboardRequests { get; private set; }

    public bool Ended { get; private set; }

    public string Screen => string.Join('\n', Rows());

    public static async Task<HostedSession> StartAsync()
    {
        HostedSession session = new();
        session.Terminal.Start(100, 30);
        await session.WaitForAsync("Offline (local data)").ConfigureAwait(false);
        return session;
    }

    public Task WaitForAsync(string text)
    {
        return WaitForAsync(() => Screen.Contains(text, StringComparison.Ordinal), text);
    }

    public async Task WaitForAsync(Func<bool> met, string expected)
    {
        DateTimeOffset limit = DateTimeOffset.UtcNow.AddSeconds(20);
        while (!met())
        {
            if (DateTimeOffset.UtcNow > limit)
            {
                throw new TimeoutException($"Waited for '{expected}'. Screen:\n{Screen}");
            }

            await Task.Delay(50, CancellationToken.None).ConfigureAwait(false);
        }
    }

    public (int Column, int Row) Find(string text)
    {
        string[] rows = Rows();
        int row = Array.FindIndex(rows, line => line.Contains(text, StringComparison.Ordinal));
        return row < 0 ? throw new InvalidOperationException($"'{text}' is not on the screen:\n{Screen}") : (rows[row].IndexOf(text, StringComparison.Ordinal), row);
    }

    public void Tap(string text)
    {
        (int column, int row) = Find(text);
        Terminal.Tap(column, row);
    }

    public async Task OpenFolderAsync(string name)
    {
        Terminal.Press(TerminalKey.F3);
        await WaitForAsync("Open Folder ═").ConfigureAwait(false);
        for (int step = 0; step < 40 && !SelectedRow(name); step++)
        {
            Terminal.Press(TerminalKey.Down);
            await Task.Delay(100, CancellationToken.None).ConfigureAwait(false);
        }

        Terminal.Press(TerminalKey.Enter);
        await WaitForAsync("type 'help'").ConfigureAwait(false);
    }

    public async ValueTask DisposeAsync()
    {
        await Terminal.DisposeAsync().ConfigureAwait(false);
        await _services.DisposeAsync().ConfigureAwait(false);
        _exports.Delete(recursive: true);
    }

    // The highlighted row of the folder list has the green background.
    private bool SelectedRow(string name)
    {
        if (!Screen.Contains(name, StringComparison.Ordinal))
        {
            return false;
        }

        (int column, int row) = Find(name);
        ScreenFrame frame = Terminal.Frame!;
        return frame.Cells[(row * frame.Columns) + column].Background is 0x00AA00;
    }

    private string[] Rows()
    {
        ScreenFrame? frame = Terminal.Frame;
        return frame is null
            ? []
            : [.. Enumerable.Range(0, frame.Rows).Select(row => string.Concat(frame.Cells.Skip(row * frame.Columns).Take(frame.Columns).Select(static cell => cell.Text)))];
    }
}
