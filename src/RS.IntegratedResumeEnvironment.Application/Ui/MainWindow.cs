using RS.IntegratedResumeEnvironment.Application.Ui.Styling;
using RS.IntegratedResumeEnvironment.Application.Ui.Views;
using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Application.Ui;

internal sealed class MainWindow : Window
{
    public MainWindow(MainWindowActions actions)
    {
        ArgumentNullException.ThrowIfNull(actions);
        BorderStyle = LineStyle.None;
        SchemeName = BorlandSchemes.Desktop;
        Explorer = new ExplorerPanel { X = 0, Y = 1, Width = Dim.Percent(28), Height = Dim.Percent(62) };
        Editor = new EditorPanel { X = Pos.Right(Explorer), Y = 1, Width = Dim.Fill(), Height = Dim.Percent(62) };
        Terminal = new TerminalPanel { X = 0, Y = Pos.Bottom(Explorer), Width = Dim.Fill(), Height = Dim.Fill(1) };
        Add(Explorer, Editor, Terminal, BuildMenu(actions), BuildStatus(actions));
    }

    public ExplorerPanel Explorer { get; }

    public EditorPanel Editor { get; }

    public TerminalPanel Terminal { get; }

    private Shortcut Origin { get; } = new() { Title = "Loading..." };

    public void SetStatus(string text)
    {
        Origin.Title = text;
        Origin.SetNeedsDraw();
    }

    public void ApplyTheme(bool dark)
    {
        SchemeName = dark ? BorlandSchemes.Desktop : BorlandSchemes.LightDesktop;
        SetNeedsDraw();
    }

    private static MenuBar BuildMenu(MainWindowActions actions)
    {
        return new MenuBar(
        [
            new MenuBarItem(
                "_File",
                [
                    new MenuItem("_Open Folder...", "Choose an application", actions.OpenFolder, Key.F2),
                    new MenuItem("_Close Folder", "Unload the application", actions.CloseFolder, Key.Empty),
                    new MenuItem("E_xit", "Leave the program", actions.Exit, Key.X.WithAlt),
                ]),
            new MenuBarItem("_Run", [new MenuItem("_Run", "Run the default command", actions.Run, Key.F3)]),
            new MenuBarItem(
                "_View",
                [
                    new MenuItem("_Terminal", "Focus the terminal", actions.FocusTerminal, Key.F4),
                    new MenuItem("_Dark theme", "Borland blue", actions.DarkTheme, Key.Empty),
                    new MenuItem("_Light theme", "High contrast light", actions.LightTheme, Key.Empty),
                ]),
            new MenuBarItem(
                "_Language",
                [
                    new MenuItem("_English", "English profile", actions.English, Key.Empty),
                    new MenuItem("_Spanish", "Perfil en español", actions.Spanish, Key.Empty),
                ]),
            new MenuBarItem(
                "_Help",
                [
                    new MenuItem("_About", "About this program", actions.About, Key.F1),
                    new MenuItem("_Links", "Blog, GitHub and LinkedIn", actions.Links, Key.Empty),
                ]),
        ]);
    }

    private StatusBar BuildStatus(MainWindowActions actions)
    {
        return new StatusBar(
        [
            new Shortcut(Key.F1, "Help", actions.About, string.Empty),
            new Shortcut(Key.F2, "Open", actions.OpenFolder, string.Empty),
            new Shortcut(Key.F3, "Run", actions.Run, string.Empty),
            new Shortcut(Key.F4, "Terminal", actions.FocusTerminal, string.Empty),
            new Shortcut(Key.X.WithAlt, "Exit", actions.Exit, string.Empty),
            Origin,
        ]);
    }
}
