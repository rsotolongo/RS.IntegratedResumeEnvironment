using System.Drawing;
using Terminal.Gui.App;
using Terminal.Gui.Drawing;
using Terminal.Gui.Drivers;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Tui.Views;

internal sealed class DosCursor
{
    private const string _bar = "▂";
    private const int _pollMilliseconds = 50;
    private const long _blinkMilliseconds = 500;

    private readonly IApplication _app;
    private readonly List<Overlay> _overlays = [];
    private readonly bool _showPointer;
    private Point? _pointer;
    private Point? _caret;
    private bool _blinkOn = true;

    private DosCursor(IApplication app, bool showPointer)
    {
        _app = app;
        _showPointer = showPointer;
    }

    public static void Install(IApplication app, bool showPointer = true)
    {
        ArgumentNullException.ThrowIfNull(app);
        DosCursor cursor = new(app, showPointer);
        app.LayoutAndDrawComplete += (_, _) => cursor.OnDrawn();
        app.Iteration += (_, _) => cursor.HideTerminalCursor();
        _ = app.AddTimeout(TimeSpan.FromMilliseconds(_pollMilliseconds), cursor.OnTick);
    }

    private static bool Matches(Cell cell, string grapheme, Terminal.Gui.Drawing.Attribute attribute)
    {
        return string.Equals(cell.Grapheme, grapheme, StringComparison.Ordinal) && cell.Attribute == attribute;
    }

    private static bool Contains(IDriver driver, Point at)
    {
        return new Rectangle(0, 0, driver.Cols, driver.Rows).Contains(at);
    }

    private static void Write(IDriver driver, Point at, string grapheme, Terminal.Gui.Drawing.Attribute attribute)
    {
        driver.CurrentAttribute = attribute;
        driver.Move(at.X, at.Y);
        driver.AddStr(grapheme);
    }

    private bool OnTick()
    {
        bool blink = (Environment.TickCount64 / _blinkMilliseconds) % 2 is 0;
        Point? mouse = _app.Mouse.LastMousePosition;
        bool changed = blink != _blinkOn || mouse != _pointer;
        _blinkOn = blink;
        _pointer = mouse;
        HideTerminalCursor();
        Repaint(changed);
        return true;
    }

    private void Repaint(bool changed)
    {
        if (!changed || _app.Driver is not { } driver)
        {
            return;
        }

        Restore(driver);
        PaintOverlays(driver);
        driver.Refresh();
    }

    private void HideTerminalCursor()
    {
        if (_app.Driver is not { } driver || driver.GetCursor() is not { Position: { } position } cursor || cursor.Style is CursorStyle.Hidden)
        {
            return;
        }

        _caret = position;
        driver.SetCursor(new Cursor { Position = null, Style = CursorStyle.Hidden });
        driver.SetCursorNeedsUpdate(needsUpdate: true);
    }

    private void OnDrawn()
    {
        HideTerminalCursor();
        if (_app.Driver is not { } driver)
        {
            return;
        }

        Restore(driver);
        if (_app.TopRunnableView is BorlandDialog dialog)
        {
            dialog.PaintShadow(driver);
        }

        PaintOverlays(driver);
        driver.Refresh();
    }

    private void Restore(IDriver driver)
    {
        if (driver.Contents is not { } contents)
        {
            return;
        }

        for (int index = _overlays.Count - 1; index >= 0; index--)
        {
            Overlay overlay = _overlays[index];
            if (Contains(driver, overlay.At) && Matches(contents[overlay.At.Y, overlay.At.X], overlay.Written, overlay.WrittenAttribute))
            {
                Write(driver, overlay.At, overlay.Original, overlay.OriginalAttribute);
            }
        }

        _overlays.Clear();
    }

    private void PaintOverlays(IDriver driver)
    {
        PaintCaret(driver);
        PaintPointer(driver);
    }

    private void PaintCaret(IDriver driver)
    {
        if (!_blinkOn || _caret is not { } caret || _app.TopRunnableView?.MostFocused is not TextField)
        {
            return;
        }

        Paint(driver, caret, underline: true);
    }

    private void PaintPointer(IDriver driver)
    {
        if (!_showPointer || _pointer is not { } pointer)
        {
            return;
        }

        Paint(driver, pointer, underline: false);
    }

    private void Paint(IDriver driver, Point at, bool underline)
    {
        if (driver.Contents is not { } contents || !Contains(driver, at))
        {
            return;
        }

        Cell cell = contents[at.Y, at.X];
        Terminal.Gui.Drawing.Attribute shown = cell.Attribute ?? driver.GetAttribute();
        string text = string.IsNullOrEmpty(cell.Grapheme) ? " " : cell.Grapheme;
        bool bar = underline && text is " ";
        string written = bar ? _bar : text;
        Terminal.Gui.Drawing.Attribute writtenAttribute = bar ? shown : new Terminal.Gui.Drawing.Attribute(shown.Background, shown.Foreground);
        _overlays.Add(new Overlay(at, text, shown, written, writtenAttribute));
        Write(driver, at, written, writtenAttribute);
    }

    private readonly record struct Overlay(Point At, string Original, Terminal.Gui.Drawing.Attribute OriginalAttribute, string Written, Terminal.Gui.Drawing.Attribute WrittenAttribute);
}
