using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Features.Catalog;
using RS.IntegratedResumeEnvironment.Application.Features.Content;
using RS.IntegratedResumeEnvironment.Application.Features.Terminal;
using RS.IntegratedResumeEnvironment.Application.Ui.Dialogs;
using RS.IntegratedResumeEnvironment.Application.Ui.Styling;
using RS.IntegratedResumeEnvironment.Application.Ui.Views;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Domain.Terminal;
using Terminal.Gui.App;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Presenters;

internal sealed class WorkspaceController
{
    private const int _replayMilliseconds = 75;

    private readonly IApplication _app;
    private readonly ISender _sender;
    private readonly BackgroundWork _work;
    private readonly ResultScreenPresenter _screens;
    private IReadOnlyList<OpenableApplication> _applications = [];
    private OpenableApplication? _open;
    private DataOrigin? _origin;
    private int _fileRequest;

    public WorkspaceController(IApplication app, ISender sender, BackgroundWork work, string downloadsDirectory)
    {
        _app = app;
        _sender = sender;
        _work = work;
        Window = new MainWindow(new MainWindowActions(OpenFolder, CloseFolder, Exit, Run, FocusTerminal, DarkTheme, LightTheme, English, Spanish, About, Links));
        _screens = new ResultScreenPresenter(app, sender, work, downloadsDirectory);
        Window.Explorer.FileSelected += OnFileSelected;
        Window.Terminal.CommandEntered += OnCommandEntered;
    }

    public MainWindow Window { get; }

    public void Start()
    {
        if (_app.Screen.Width < 80 || _app.Screen.Height < 24)
        {
            DialogFactory.ShowMessage(_app, "Small terminal", "The terminal is smaller than 80x24. Some panels may be cramped.");
        }

        _app.Keyboard.KeyDown += OnKeyDown;
        _work.Start(LoadApplicationsAsync);
    }

    private static string DescribeLanguage(Locale locale)
    {
        return locale is Locale.Es ? "ES" : "EN";
    }

    private static string DescribeOrigin(DataOrigin? origin)
    {
        return origin switch
        {
            DataOrigin.Live => "Live",
            DataOrigin.Local => "Offline (local data)",
            null => "Loading...",
            _ => "Unknown",
        };
    }

    private void OnKeyDown(object? sender, Terminal.Gui.Input.Key key)
    {
        if (_app.TopRunnableView != Window)
        {
            return;
        }

        key.Handled = Window.HandleKey(key);
    }

    private Task OnUiAsync(Action action, CancellationToken ct)
    {
        return _app.InvokeAsync(action, ct);
    }

    private async Task LoadApplicationsAsync(CancellationToken ct)
    {
        Result<ApplicationsResponse, Error> result = await _sender.SendAsync(new GetApplicationsQuery(), ct).ConfigureAwait(false);
        await OnUiAsync(() => OnApplicationsLoaded(result), ct).ConfigureAwait(false);
    }

    private void OnApplicationsLoaded(Result<ApplicationsResponse, Error> result)
    {
        if (!result.IsSuccess)
        {
            DialogFactory.ShowMessage(_app, "Data unavailable", result.Error.Description);
            return;
        }

        _applications = result.Value.Applications;
        _origin = result.Value.Origin;
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        string folder = _open is null ? "no folder" : _open.Entry.Name;
        Window.SetStatus($"{DescribeOrigin(_origin)} | {DescribeLanguage(_screens.Locale)} | {folder}");
    }

    private void OpenFolder()
    {
        _work.Start(OpenFolderAsync);
    }

    private async Task OpenFolderAsync(CancellationToken ct)
    {
        if (_applications.Count is 0)
        {
            DialogFactory.ShowMessage(_app, "Open Folder", "The applications are still loading.");
            return;
        }

        string[] names = [.. _applications.Select(static item => item.Script.Name)];
        int? chosen = await DialogFactory.PickAsync(_app, "Open Folder", names, ct).ConfigureAwait(false);
        if (chosen is not { } index)
        {
            return;
        }

        await OnUiAsync(() => Open(_applications[index]), ct).ConfigureAwait(false);
    }

    private void Open(OpenableApplication application)
    {
        _open = application;
        _fileRequest++;
        Window.ShowPanels(visible: true);
        Window.Explorer.Load(application.Entry.Root);
        Window.Editor.Clear();
        Window.Terminal.Clear();
        Window.Terminal.Commands = [.. application.Script.Commands.Select(static command => command.Input)];
        Window.Terminal.Append(StyledLine.Of($"{application.Script.Name} - type 'help' for the commands", SpanStyle.Dim));
        RefreshStatus();
        Window.Terminal.FocusInput();
    }

    private void CloseFolder()
    {
        _open = null;
        _fileRequest++;
        Window.ShowPanels(visible: false);
        Window.Explorer.Clear();
        Window.Editor.Clear();
        Window.Terminal.Clear();
        Window.Terminal.Commands = [];
        RefreshStatus();
    }

    private void Exit()
    {
        _app.RequestStop(Window);
    }

    private void FocusTerminal()
    {
        Window.Terminal.FocusInput();
    }

    private void DarkTheme()
    {
        _screens.Dark = true;
        Window.ApplyTheme(dark: true);
    }

    private void LightTheme()
    {
        _screens.Dark = false;
        Window.ApplyTheme(dark: false);
    }

    private void English()
    {
        _screens.Locale = Locale.En;
        RefreshStatus();
    }

    private void Spanish()
    {
        _screens.Locale = Locale.Es;
        RefreshStatus();
    }

    private void About()
    {
        DialogFactory.ShowMessage(_app, "About", "RS Integrated Resume Environment\n\nA Turbo Vision style port of the interactive resume.");
    }

    private void Links()
    {
        DialogFactory.ShowMessage(_app, "Links", "Blog:      https://blog.ricardosotolongo.com\n\nGitHub:    https://github.com/rsotolongo\n\nLinkedIn:  https://linkedin.com/in/rsotolongo");
    }

    private void Run()
    {
        if (_open is null)
        {
            DialogFactory.ShowMessage(_app, "Run", "Open a folder first (F3).");
            return;
        }

        ApplicationScript script = _open.Script;
        _work.Start(ct => RunDefaultAsync(script, ct));
    }

    private async Task RunDefaultAsync(ApplicationScript script, CancellationToken ct)
    {
        Result<CommandScript, Error> command = await _sender.SendAsync(new GetRunCommandQuery(script), ct).ConfigureAwait(false);
        await OnUiAsync(() => OnRunCommandChosen(command), ct).ConfigureAwait(false);
    }

    private void OnRunCommandChosen(Result<CommandScript, Error> command)
    {
        if (!command.IsSuccess)
        {
            DialogFactory.ShowMessage(_app, "Run", command.Error.Description);
            return;
        }

        Submit(command.Value.Input);
    }

    private void OnFileSelected(object? sender, FileSelectedEventArgs args)
    {
        int request = ++_fileRequest;
        GetFileTextQuery query = new(args.File.Name, args.File.Lines, Window.Editor.TextWidth, Invert: !_screens.Dark);
        _work.Start(ct => LoadFileAsync(query, request, ct));
    }

    private async Task LoadFileAsync(GetFileTextQuery query, int request, CancellationToken ct)
    {
        Result<FileText, Error> text = await _sender.SendAsync(query, ct).ConfigureAwait(false);
        List<StyledLine> lines = text.IsSuccess
            ? [.. text.Value.Lines.Select(line => SyntaxHighlighter.Highlight(line, text.Value.Language))]
            : [StyledLine.Of(text.Error.Description, SpanStyle.Red)];
        await OnUiAsync(() => ShowFile(query.FileName, lines, request), ct).ConfigureAwait(false);
    }

    // A slow image must not replace a file selected after it.
    private void ShowFile(string fileName, IReadOnlyList<StyledLine> lines, int request)
    {
        if (request != _fileRequest)
        {
            return;
        }

        Window.Editor.Show(fileName, lines);
    }

    private void OnCommandEntered(object? sender, CommandEnteredEventArgs args)
    {
        Submit(args.Input);
    }

    private void Submit(string input)
    {
        if (_open is null)
        {
            Window.Terminal.Append(StyledLine.Of("No folder is open. Press F3 to open one.", SpanStyle.Red));
            return;
        }

        ApplicationScript script = _open.Script;
        _work.Start(ct => ExecuteAsync(script, input, ct));
    }

    private async Task ExecuteAsync(ApplicationScript script, string input, CancellationToken ct)
    {
        Result<TerminalExecution, Error> result = await _sender.SendAsync(new ExecuteTerminalCommandCommand(script, input), ct).ConfigureAwait(false);
        await OnUiAsync(() => Present(script, input, result), ct).ConfigureAwait(false);
    }

    private void Present(ApplicationScript script, string input, Result<TerminalExecution, Error> result)
    {
        if (!result.IsSuccess)
        {
            Window.Terminal.Append(StyledLine.Of("> " + input, SpanStyle.Cyan));
            Window.Terminal.Append(StyledLine.Of(result.Error.Description, SpanStyle.Red));
            return;
        }

        if (result.Value.Clear)
        {
            Window.Terminal.Clear();
            return;
        }

        Window.Terminal.Append(StyledLine.Of("> " + input, SpanStyle.Cyan));
        Replay(result.Value.Lines, result.Value.OpensResultScreen ? () => _screens.Show(script) : static () => { });
    }

    private void Replay(IReadOnlyList<OutputLine> lines, Action onDone)
    {
        int next = 0;
        _app.AddTimeout(
            TimeSpan.FromMilliseconds(_replayMilliseconds),
            () =>
            {
                if (next < lines.Count)
                {
                    Window.Terminal.Append(OutputLineMapper.Map(lines[next]));
                    next++;
                    return true;
                }

                onDone();
                return false;
            });
    }
}
