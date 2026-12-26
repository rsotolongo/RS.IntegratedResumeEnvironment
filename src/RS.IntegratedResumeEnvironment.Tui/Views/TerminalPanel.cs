using RS.IntegratedResumeEnvironment.Application.Rendering;
using RS.IntegratedResumeEnvironment.Tui.Styling;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Tui.Views;

internal sealed class TerminalPanel : BorlandFrame
{
    private readonly List<string> _history = [];
    private int _historyIndex;

    public TerminalPanel()
        : base(BorlandSchemes.Frame, BorlandSchemes.Console)
    {
        SetCaption("Terminal");
        Body.Add(Output, Prompt, Input);
        AttachScroll(Output);
        FocusTarget = Input;
        Input.KeyDown += OnInputKeyDown;
    }

    public event EventHandler<CommandEnteredEventArgs>? CommandEntered;

    public IReadOnlyList<string> Commands { get; set; } = [];

    private ScrollTextView Output { get; } = new() { X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill(1), SchemeName = BorlandSchemes.Console };

    private Label Prompt { get; } = new() { X = 0, Y = Pos.AnchorEnd(1), Text = "> ", SchemeName = BorlandSchemes.Console };

    private TextField Input { get; } = new() { X = 2, Y = Pos.AnchorEnd(1), Width = Dim.Fill(), SchemeName = BorlandSchemes.Console };

    public void Append(StyledLine line)
    {
        Output.Append(line);
    }

    public void Clear()
    {
        Output.Lines = [];
    }

    public void UseScheme(string content)
    {
        Body.SchemeName = content;
        Output.SchemeName = content;
        Prompt.SchemeName = content;
        Input.SchemeName = content;
        SetNeedsDraw();
    }

    public void FocusInput()
    {
        Input.SetFocus();
    }

    private static int HistoryStep(Key key)
    {
        if (key == Key.CursorUp)
        {
            return -1;
        }

        return key == Key.CursorDown ? 1 : 0;
    }

    private void OnInputKeyDown(object? sender, Key key)
    {
        if (key == Key.Enter)
        {
            Submit();
            key.Handled = true;
            return;
        }

        int step = HistoryStep(key);
        if (step is not 0)
        {
            Recall(step);
            key.Handled = true;
            return;
        }

        if (key != Key.Tab)
        {
            return;
        }

        Complete();
        key.Handled = true;
    }

    private void Submit()
    {
        string entered = (Input.Value ?? string.Empty).Trim();
        Input.Value = string.Empty;
        if (entered.Length is 0)
        {
            return;
        }

        _history.Add(entered);
        _historyIndex = _history.Count;
        CommandEntered?.Invoke(this, new CommandEnteredEventArgs(entered));
    }

    private void Recall(int step)
    {
        if (_history.Count is 0)
        {
            return;
        }

        _historyIndex = Math.Clamp(_historyIndex + step, 0, _history.Count);
        Input.Value = _historyIndex < _history.Count ? _history[_historyIndex] : string.Empty;
    }

    private void Complete()
    {
        string typed = Input.Value ?? string.Empty;
        string? match = Commands.Concat(["clear", "help"]).FirstOrDefault(command => command.StartsWith(typed, StringComparison.Ordinal) && command.Length > typed.Length);
        if (match is null)
        {
            return;
        }

        Input.Value = match;
    }
}
