using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Tui.Presenters;
using RS.IntegratedResumeEnvironment.Tui.Styling;
using RS.IntegratedResumeEnvironment.Tui.Views;
using Terminal.Gui.App;
using Terminal.Gui.Drivers;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Tui.Hosting;

/// <summary>
/// Runs the console's screens for a host that draws the cells and reads the keys and touches itself.
/// </summary>
public sealed class HostedTerminal : IAsyncDisposable
{
    private readonly IServiceProvider _services;
    private readonly IHostPlatform _platform;
    private readonly string _exportDirectory;
    private readonly CancellationTokenSource _cancellation = new();
    private Action<Action<IApplication>>? _post;
    private MainWindow? _window;
    private HostedOutput? _output;
    private Action<IOutputBuffer>? _present;
    private Task? _loop;

    /// <summary>
    /// Initializes a new instance of the <see cref="HostedTerminal"/> class.
    /// </summary>
    /// <param name="services">The provider of the use cases, registered with AddTui.</param>
    /// <param name="platform">What the host does for the screens.</param>
    /// <param name="exportDirectory">Where downloads are written.</param>
    public HostedTerminal(IServiceProvider services, IHostPlatform platform, string exportDirectory)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(platform);
        ArgumentException.ThrowIfNullOrWhiteSpace(exportDirectory);
        _services = services;
        _platform = platform;
        _exportDirectory = exportDirectory;
    }

    /// <summary>
    /// A new picture is in <see cref="Frame"/>. Raised on the terminal's thread.
    /// </summary>
    public event EventHandler? FrameChanged;

    /// <summary>
    /// The user wants to type.
    /// </summary>
    public event EventHandler? KeyboardRequested;

    /// <summary>
    /// The program ended because the user left it.
    /// </summary>
    public event EventHandler? Exited;

    /// <summary>
    /// The program ended because of an error, which has been logged.
    /// </summary>
    public event EventHandler? Failed;

    /// <summary>
    /// Gets the latest picture, or null before the first one.
    /// </summary>
    public ScreenFrame? Frame { get; private set; }

    /// <summary>
    /// Starts the program on a screen of this size. Later calls do nothing.
    /// </summary>
    /// <param name="columns">The width in cells.</param>
    /// <param name="rows">The height in cells.</param>
    public void Start(int columns, int rows)
    {
        if (_loop is not null)
        {
            return;
        }

        _output = new HostedOutput(columns, rows, buffer => _present?.Invoke(buffer));
        _loop = Task.Factory.StartNew(RunAsync, _cancellation.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default).Unwrap();
        _ = _loop.ContinueWith(Report, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
    }

    /// <summary>
    /// Changes the size of the screen.
    /// </summary>
    /// <param name="columns">The width in cells.</param>
    /// <param name="rows">The height in cells.</param>
    public void Resize(int columns, int rows)
    {
        OnTerminal(_ => _output?.SetSize(columns, rows));
    }

    /// <summary>
    /// Presses a key.
    /// </summary>
    /// <param name="key">The key.</param>
    /// <param name="modifiers">The modifiers held.</param>
    public void Press(TerminalKey key, KeyModifiers modifiers = KeyModifiers.None)
    {
        OnTerminal(app => app.Keyboard.RaiseKeyDownEvent(With(Named(key), modifiers)));
    }

    /// <summary>
    /// Types characters.
    /// </summary>
    /// <param name="text">The characters; a new line is Enter.</param>
    /// <param name="modifiers">The modifiers held.</param>
    public void Type(string text, KeyModifiers modifiers = KeyModifiers.None)
    {
        ArgumentNullException.ThrowIfNull(text);
        foreach (char character in text)
        {
            Key key = character is '\n' ? Key.Enter : (Key)character;
            OnTerminal(app => app.Keyboard.RaiseKeyDownEvent(With(key, modifiers)));
        }
    }

    /// <summary>
    /// Taps a cell: clicks it, asks for the keyboard on a text field and opens a link in a dialog.
    /// </summary>
    /// <param name="column">The column.</param>
    /// <param name="row">The row.</param>
    /// <param name="doubleTap">Whether this is the second tap.</param>
    public void Tap(int column, int row, bool doubleTap = false)
    {
        System.Drawing.Point at = new(column, row);
        OnTerminal(app => Click(app, at, doubleTap));
    }

    /// <summary>
    /// Asks to type: the command line takes the focus when it is on screen.
    /// </summary>
    public void RequestKeyboard()
    {
        OnTerminal(app =>
        {
            if (app.TopRunnableView == _window && _window!.Terminal.Visible)
            {
                _window.Terminal.FocusInput();
            }

            KeyboardRequested?.Invoke(this, EventArgs.Empty);
        });
    }

    /// <summary>
    /// Scrolls what is under a cell.
    /// </summary>
    /// <param name="column">The column.</param>
    /// <param name="row">The row.</param>
    /// <param name="lines">The number of lines; negative scrolls up.</param>
    public void Scroll(int column, int row, int lines)
    {
        System.Drawing.Point at = new(column, row);
        OnTerminal(app => ScrollAt(app, at, lines));
    }

    /// <summary>
    /// Selects text by dragging.
    /// </summary>
    /// <param name="column">The column.</param>
    /// <param name="row">The row.</param>
    /// <param name="phase">The step of the drag.</param>
    public void Select(int column, int row, SelectPhase phase)
    {
        System.Drawing.Point at = new(column, row);
        OnTerminal(app =>
        {
            if (phase is not SelectPhase.End)
            {
                Raise(app, at, MouseFlags.LeftButtonPressed);
                return;
            }

            Raise(app, at, MouseFlags.LeftButtonReleased);
            app.Keyboard.RaiseKeyDownEvent(Key.C.WithCtrl);
        });
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        await _cancellation.CancelAsync().ConfigureAwait(false);

        // Each request closes the top dialog only, so ask until the program's own window has closed too.
        while (_loop is { IsCompleted: false })
        {
            OnTerminal(static app => app.RequestStop());
            await Task.WhenAny(_loop, Task.Delay(TimeSpan.FromMilliseconds(50), CancellationToken.None)).ConfigureAwait(false);
        }

        _cancellation.Dispose();
        _output?.Dispose();
    }

    private static Key Named(TerminalKey key)
    {
        return key switch
        {
            TerminalKey.Enter => Key.Enter,
            TerminalKey.Tab => Key.Tab,
            TerminalKey.Backspace => Key.Backspace,
            TerminalKey.Delete => Key.Delete,
            TerminalKey.Escape => Key.Esc,
            TerminalKey.Up => Key.CursorUp,
            TerminalKey.Down => Key.CursorDown,
            TerminalKey.Left => Key.CursorLeft,
            TerminalKey.Right => Key.CursorRight,
            TerminalKey.Home => Key.Home,
            TerminalKey.End => Key.End,
            TerminalKey.PageUp => Key.PageUp,
            TerminalKey.PageDown => Key.PageDown,
            TerminalKey.F1 => Key.F1,
            TerminalKey.F3 => Key.F3,
            TerminalKey.F4 => Key.F4,
            TerminalKey.F6 => Key.F6,
            TerminalKey.F9 => Key.F9,
            TerminalKey.F10 => Key.F10,
            _ => throw new ArgumentOutOfRangeException(nameof(key), key, message: null),
        };
    }

    private static Key With(Key key, KeyModifiers modifiers)
    {
        Key shifted = modifiers.HasFlag(KeyModifiers.Shift) ? key.WithShift : key;
        Key controlled = modifiers.HasFlag(KeyModifiers.Control) ? shifted.WithCtrl : shifted;
        return modifiers.HasFlag(KeyModifiers.Alt) ? controlled.WithAlt : controlled;
    }

    private static void Raise(IApplication app, System.Drawing.Point at, MouseFlags flags)
    {
        app.Mouse.RaiseMouseEvent(new Mouse { ScreenPosition = at, Flags = flags });
    }

    private static void ScrollAt(IApplication app, System.Drawing.Point at, int lines)
    {
        View? view = app.TopRunnableView is View top ? ScreenLinks.Deepest(top, at) : null;
        if (view is ScrollTextView text)
        {
            text.ScrollBy(lines);
            return;
        }

        for (int step = 0; step < Math.Abs(lines); step++)
        {
            Raise(app, at, lines < 0 ? MouseFlags.WheeledUp : MouseFlags.WheeledDown);
        }
    }

    // Each entry leaves the queue before it runs, so that the loop of a dialog it opens takes the next one.
    private static void Handle(IApplication app, ConcurrentQueue<Action<IApplication>> input)
    {
        while (input.TryDequeue(out Action<IApplication>? action))
        {
            action(app);
        }
    }

    private static bool TappedAField(IApplication app, System.Drawing.Point at)
    {
        return app.TopRunnableView?.MostFocused is TextField field && field.FrameToScreen().Contains(at);
    }

    private static ScreenCell ToCell(Terminal.Gui.Drawing.Cell source)
    {
        Terminal.Gui.Drawing.Attribute attribute = source.Attribute.GetValueOrDefault();
        return new ScreenCell(source.Grapheme ?? " ", Rgb(attribute.Foreground), Rgb(attribute.Background));
    }

    private static int Rgb(Terminal.Gui.Drawing.Color colour)
    {
        return (colour.R << 16) | (colour.G << 8) | colour.B;
    }

    private void Click(IApplication app, System.Drawing.Point at, bool doubleTap)
    {
        View? top = app.TopRunnableView;
        Uri? link = top is null || top == _window ? null : ScreenLinks.At(top, at);
        Raise(app, at, MouseFlags.LeftButtonPressed);
        Raise(app, at, MouseFlags.LeftButtonReleased);
        Raise(app, at, MouseFlags.LeftButtonClicked);
        if (doubleTap)
        {
            Raise(app, at, MouseFlags.LeftButtonDoubleClicked);
        }

        if (link is not null)
        {
            _platform.Open(link);
        }

        if (!TookTheCommandLine(app, at) && !TappedAField(app, at))
        {
            return;
        }

        KeyboardRequested?.Invoke(this, EventArgs.Empty);
    }

    private bool TookTheCommandLine(IApplication app, System.Drawing.Point at)
    {
        bool inside = app.TopRunnableView == _window && _window!.Terminal.Visible && _window.Terminal.Body.FrameToScreen().Contains(at);
        if (inside)
        {
            _window!.Terminal.FocusInput();
        }

        return inside;
    }

    private void OnTerminal(Action<IApplication> action)
    {
        _post?.Invoke(action);
    }

    // Input waits for the loop of the thread the application runs on, and frames are read on it. A timer would
    // not do: a dialog opened by a key or a touch runs its own loop inside the handler, and no timer fires again
    // until the one that is running returns.
    private void Attach(IApplication app)
    {
        ConcurrentQueue<Action<IApplication>> input = new();
        app.Iteration += (_, _) => Handle(app, input);
        _post = input.Enqueue;
        _present = buffer => Present(app, buffer);
    }

    private void Detach()
    {
        _post = null;
        _present = null;
    }

    private async Task RunAsync()
    {
        BorlandSchemes.Register();
        using IApplication app = HostedApplication.Create(new HostedFactory(_output!));
        app.Init();
        app.Driver!.Clipboard = new HostedClipboard(_platform);
        DosCursor.Install(app, showPointer: false);
        AsyncServiceScope scope = _services.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            BackgroundWork work = _services.GetRequiredService<BackgroundWork>();
            WorkspaceController controller = new(app, scope.ServiceProvider.GetRequiredService<ISender>(), work, _exportDirectory, _platform.Exported);
            _window = controller.Window;
            Attach(app);
            controller.Start();
            await app.RunAsync(controller.Window, CancellationToken.None).ConfigureAwait(false);
            Detach();
            controller.Window.Dispose();
        }

        RaiseExited();
    }

    private void RaiseExited()
    {
        if (_cancellation.IsCancellationRequested)
        {
            return;
        }

        Exited?.Invoke(this, EventArgs.Empty);
    }

    private void Present(IApplication app, IOutputBuffer buffer)
    {
        if (buffer.Contents is not { } contents)
        {
            return;
        }

        var cells = new ScreenCell[buffer.Rows * buffer.Cols];
        for (int row = 0; row < buffer.Rows; row++)
        {
            for (int column = 0; column < buffer.Cols; column++)
            {
                cells[(row * buffer.Cols) + column] = ToCell(contents[row, column]);
            }
        }

        View? top = app.TopRunnableView;
        int? field = top?.MostFocused is TextField focused ? focused.FrameToScreen().Bottom : null;
        bool canGoBack = top != _window || app.Popovers?.GetActivePopover() is not null;
        Frame = new ScreenFrame(buffer.Cols, buffer.Rows, cells, field, canGoBack);
        FrameChanged?.Invoke(this, EventArgs.Empty);
    }

    private void Report(Task failed)
    {
        Exception error = failed.Exception!.GetBaseException();
        _services.GetRequiredService<ILogger<HostedTerminal>>().TerminalFailed(error);
        Failed?.Invoke(this, EventArgs.Empty);
    }
}
