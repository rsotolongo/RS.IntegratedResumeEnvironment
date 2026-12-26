using Android.Content;
using Android.Widget;
using RS.IntegratedResumeEnvironment.Tui.Hosting;

namespace RS.IntegratedResumeEnvironment.Android;

// Large keys beside the screen, for what a row of the console is too small to tap comfortably.
internal sealed class SideKeys : LinearLayout
{
    public SideKeys(Context context, HostedTerminal terminal, Action keyboard)
        : base(context)
    {
        Orientation = Orientation.Vertical;
        AddRow(
            Key("Menu", "Menu", () => terminal.Press(TerminalKey.F10)),
            Key("Kbd", "Keyboard", () =>
            {
                keyboard();
                terminal.RequestKeyboard();
            }));
        AddRow(
            Key("Esc", "Escape", () => terminal.Press(TerminalKey.Escape)),
            Key("Tab", "Tab", () => terminal.Press(TerminalKey.Tab)));
        AddRow(
            Key("▲", "Up", () => terminal.Press(TerminalKey.Up)),
            Key("▼", "Down", () => terminal.Press(TerminalKey.Down)));
        AddRow(
            Key("◄", "Left", () => terminal.Press(TerminalKey.Left)),
            Key("►", "Right", () => terminal.Press(TerminalKey.Right)));
        AddRow(
            Key("Enter", "Enter", () => terminal.Press(TerminalKey.Enter)),
            Key("Run", "Run", () => terminal.Press(TerminalKey.F9, KeyModifiers.Control)));
    }

    private global::Android.Widget.Button Key(string label, string spoken, Action press)
    {
        global::Android.Widget.Button button = new(Context) { Text = label, ContentDescription = spoken };
        button.SetAllCaps(allCaps: false);
        button.SetPadding(0, 0, 0, 0);
        button.SetTextColor(global::Android.Graphics.Color.Black);
        button.SetBackgroundColor(global::Android.Graphics.Color.Rgb(0xAA, 0xAA, 0xAA));
        button.Click += (_, _) => press();
        return button;
    }

    private void AddRow(global::Android.Widget.Button first, global::Android.Widget.Button second)
    {
        LinearLayout row = new(Context) { Orientation = Orientation.Horizontal };
        foreach (global::Android.Widget.Button button in new[] { first, second })
        {
            using LayoutParams cell = new(0, LayoutParams.MatchParent, 1);
            cell.SetMargins(2, 2, 2, 2);
            row.AddView(button, cell);
        }

        using LayoutParams line = new(LayoutParams.MatchParent, 0, 1);
        AddView(row, line);
    }
}
