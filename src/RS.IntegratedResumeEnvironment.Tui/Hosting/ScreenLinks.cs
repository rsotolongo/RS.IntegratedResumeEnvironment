using System.Drawing;
using System.Text.RegularExpressions;
using RS.IntegratedResumeEnvironment.Tui.Views;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Tui.Hosting;

// The link under a touch, read from the text of the view so that one cut off by the screen is still whole.
internal static partial class ScreenLinks
{
    [GeneratedRegex(@"https?://\S+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 500)]
    private static partial Regex Url { get; }

    public static Uri? InLine(string line, int column)
    {
        Match? found = Url.Matches(line).FirstOrDefault(match => column >= match.Index && column < match.Index + match.Length);
        return found is not null && Uri.TryCreate(found.Value.TrimEnd('.', ',', ';', ')', '"'), UriKind.Absolute, out Uri? url) ? url : null;
    }

    public static Uri? At(View root, Point screen)
    {
        View view = Deepest(root, screen);
        Rectangle frame = view.FrameToScreen();
        int row = screen.Y - frame.Y;
        int column = screen.X - frame.X;
        return view switch
        {
            ScrollTextView text => InLine(text.LineAt(row), column + text.State.Left),
            Label label => InLine(label.Text.Split('\n').ElementAtOrDefault(row) ?? string.Empty, column),
            _ => null,
        };
    }

    public static View Deepest(View view, Point screen)
    {
        View? child = view.SubViews.LastOrDefault(item => item.Visible && item.FrameToScreen().Contains(screen));
        return child is null ? view : Deepest(child, screen);
    }
}
