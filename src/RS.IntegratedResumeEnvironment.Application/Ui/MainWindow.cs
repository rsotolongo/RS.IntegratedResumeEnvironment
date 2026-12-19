using RS.IntegratedResumeEnvironment.Application.Ui.Styling;
using RS.IntegratedResumeEnvironment.Application.Ui.Views;
using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Application.Ui;

internal sealed class MainWindow : Window
{
    private bool _dark = true;

    public MainWindow(MainWindowActions actions)
    {
        ArgumentNullException.ThrowIfNull(actions);
        BorderStyle = LineStyle.None;
        SchemeName = BorlandSchemes.Desktop;
        Explorer = new ExplorerPanel { X = 0, Y = 1, Width = Dim.Percent(28), Height = Dim.Fill(1), Visible = false };
        Editor = new EditorPanel
        {
            X = Pos.Right(Explorer),
            Y = 1,
            Width = Dim.Fill(),
            Height = Dim.Percent(62),
            Visible = false,
        };
        Terminal = new TerminalPanel
        {
            X = Pos.Right(Explorer),
            Y = Pos.Bottom(Editor),
            Width = Dim.Fill(),
            Height = Dim.Fill(1),
            Visible = false,
        };
        Explorer.CloseRequested += (_, _) => actions.CloseFolder();
        Terminal.CloseRequested += (_, _) => actions.CloseFolder();
        Editor.CloseRequested += (_, _) => Editor.Clear();
        Status = BuildStatus(actions);
        Add(Explorer, Editor, Terminal, BuildMenu(actions), Status);
    }

    public ExplorerPanel Explorer { get; }

    public EditorPanel Editor { get; }

    public TerminalPanel Terminal { get; }

    private StatusLine Status { get; }

    public void SetStatus(string text)
    {
        Status.SetOrigin(text);
    }

    public bool HandleKey(Key key)
    {
        ArgumentNullException.ThrowIfNull(key);
        if (key == Key.Tab || key == Key.F6)
        {
            return CycleFocus(1);
        }

        return key == Key.Tab.WithShift || key == Key.F6.WithShift ? CycleFocus(-1) : Status.Handle(key);
    }

    public void ShowPanels(bool visible)
    {
        Explorer.Visible = visible;
        Editor.Visible = visible;
        Terminal.Visible = visible;
        SetNeedsDraw();
    }

    public void ApplyTheme(bool dark)
    {
        _dark = dark;
        string frame = dark ? BorlandSchemes.Frame : BorlandSchemes.LightFrame;
        string content = dark ? BorlandSchemes.Desktop : BorlandSchemes.LightDesktop;
        SchemeName = content;
        Explorer.ApplyScheme(frame, content);
        Editor.ApplyScheme(frame, content);
        Terminal.ApplyScheme(frame, BorlandSchemes.Console);
        SetNeedsDraw();
    }

    protected override bool OnDrawingContent(DrawContext? context)
    {
        Color gray = Vga.Gray;
        Color backdrop = _dark ? Vga.Blue : Vga.White;
        SetAttribute(new Terminal.Gui.Drawing.Attribute(in gray, in backdrop));
        string row = string.Concat(Enumerable.Repeat("▓", Viewport.Width));
        for (int y = 0; y < Viewport.Height; y++)
        {
            Move(0, y);
            AddStr(row);
        }

        return true;
    }

    private static StatusLine BuildStatus(MainWindowActions actions)
    {
        return new StatusLine(
        [
            new StatusKey(Key.F1, "F1", "Help", actions.About),
            new StatusKey(Key.F3, "F3", "Open", actions.OpenFolder),
            new StatusKey(Key.F9.WithCtrl, "Ctrl+F9", "Run", actions.Run),
            new StatusKey(Key.F4, "F4", "Terminal", actions.FocusTerminal),
            new StatusKey(Key.X.WithAlt, "Alt+X", "Exit", actions.Exit),
        ])
        {
            SchemeName = BorlandSchemes.Chrome,
        };
    }

    private bool CycleFocus(int step)
    {
        List<View> order = [.. new BorlandFrame[] { Explorer, Editor, Terminal }.Where(static panel => panel.Visible).Select(static panel => panel.FocusTarget!)];
        if (order.Count is 0)
        {
            return false;
        }

        int current = order.FindIndex(static view => view.HasFocus);
        int start = step > 0 ? -1 : order.Count;
        int next = ((current < 0 ? start : current) + step + order.Count) % order.Count;
        order[next].SetFocus();
        return true;
    }

    private MenuBar BuildMenu(MainWindowActions actions)
    {
        return new MenuBar(
        [
            Top(
                "_File",
                Item("_Open Folder...", "Choose an application", actions.OpenFolder),
                Item("_Close Folder", "Unload the application", actions.CloseFolder),
                Item("E_xit", "Leave the program", actions.Exit)),
            Top("_Run", Item("_Run", "Run the default command", actions.Run)),
            Top(
                "_View",
                Item("_Terminal", "Focus the terminal", actions.FocusTerminal),
                Item("_Dark theme", "Borland blue", actions.DarkTheme),
                Item("_Light theme", "High contrast light", actions.LightTheme)),
            Top("_Language", Item("_English", "English profile", actions.English), Item("_Spanish", "Perfil en español", actions.Spanish)),
            Top("_Help", Item("_About", "About this program", actions.About), Item("_Links", "Blog, GitHub and LinkedIn", actions.Links)),
        ])
        {
            SchemeName = BorlandSchemes.Chrome,
            Key = Key.F10,
        };
    }

    private MenuBarItem Top(string title, params MenuItem[] items)
    {
        MenuBarItem top = new(title, items);
        top.PopoverMenuOpenChanged += (_, args) => Status.SetHint(args.NewValue ? Status.Hint : null);
        return top;
    }

    private MenuItem Item(string title, string hint, Action action)
    {
        MenuItem item = new(title, string.Empty, action, Key.Empty) { Data = hint };
        item.HasFocusChanged += (_, args) => Status.SetHint(args.NewValue ? hint : Status.Hint);
        return item;
    }
}
