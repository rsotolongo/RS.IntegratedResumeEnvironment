using System.Text;
using FluentAssertions;
using RS.IntegratedResumeEnvironment.Tui.Styling;
using Terminal.Gui.App;
using Terminal.Gui.Drawing;
using Terminal.Gui.Drivers;

namespace RS.IntegratedResumeEnvironment.Tui.Tests;

internal static class VirtualScreen
{
    public static async Task<Cell[][]> CaptureAsync(Action<IApplication> arrange, bool dark)
    {
        BorlandSchemes.Register();
        using IApplication app = Terminal.Gui.App.Application.Create();
        app.Init("ansi");
        using MainWindow window = new(new MainWindowActions(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing));
        window.ShowPanels(visible: true);
        window.ApplyTheme(dark);
        Cell[][] cells = [];
        int tick = 0;

        // A dialog runs a loop inside its own callback, so the capture ticks on a timer of its own.
        app.AddTimeout(
            TimeSpan.FromMilliseconds(50),
            () =>
            {
                arrange(app);
                return false;
            });
        app.AddTimeout(
            TimeSpan.FromMilliseconds(150),
            () =>
            {
                app.LayoutAndDraw(forceRedraw: false);
                tick++;
                if (tick < 3)
                {
                    return true;
                }

                cells = cells.Length is 0 ? Copy(app) : cells;
                bool dialogOpen = app.TopRunnableView != window;
                app.RequestStop();
                return dialogOpen;
            });
        await app.RunAsync(window, CancellationToken.None).ConfigureAwait(false);
        return cells;

        static void Nothing()
        {
            // The window only has to be drawn.
        }
    }

    public static (int Row, int Column) Find(Cell[][] cells, string text)
    {
        string[] lines = [.. cells.Select(static row => Line(row))];
        int found = Array.FindIndex(lines, line => line.Contains(text, StringComparison.Ordinal));
        found.Should().BeGreaterThanOrEqualTo(0, "'{0}' must be on the screen", text);
        return (found, lines[found].IndexOf(text, StringComparison.Ordinal));
    }

    public static void Check(Cell[][] cells, string text, double minimum)
    {
        (int row, int column) = Find(cells, text);
        Terminal.Gui.Drawing.Attribute shown = cells[row][column].Attribute.GetValueOrDefault();
        Contrast.Ratio(shown.Foreground, shown.Background).Should().BeGreaterThanOrEqualTo(minimum, "'{0}' must be visible", text);
    }

    private static Cell[][] Copy(IApplication app)
    {
        IDriver driver = app.Driver!;
        return [.. Enumerable.Range(0, driver.Rows).Select(row => Enumerable.Range(0, driver.Cols).Select(column => driver.Contents![row, column]).ToArray())];
    }

    private static string Line(Cell[] row)
    {
        StringBuilder line = new();
        foreach (Cell cell in row)
        {
            line.Append(cell.Grapheme);
        }

        return line.ToString();
    }
}
