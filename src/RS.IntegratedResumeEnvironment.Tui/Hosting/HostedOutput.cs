using System.Collections.Concurrent;
using System.Drawing;
using Terminal.Gui.Drawing;
using Terminal.Gui.Drivers;

namespace RS.IntegratedResumeEnvironment.Tui.Hosting;

// A screen that is not a console: each finished buffer goes to whoever draws it.
internal sealed class HostedOutput(int columns, int rows, Action<IOutputBuffer> present) : IOutput
{
    private readonly ConcurrentQueue<SixelToRender> _sixels = new();
    private Size _size = new(columns, rows);
    private Cursor _cursor = new() { Position = null, Style = CursorStyle.Hidden };

    public bool Force16Colors { get; set; }

    public bool IsLegacyConsole { get; set; }

    public bool UseKittyGraphics { get; set; }

    public ConcurrentQueue<SixelToRender> GetSixels()
    {
        return _sixels;
    }

    public Size GetSize()
    {
        return _size;
    }

    public void SetSize(int width, int height)
    {
        _size = new Size(width, height);
    }

    public void SetCursor(Cursor cursor)
    {
        _cursor = cursor;
    }

    public Cursor GetCursor()
    {
        return _cursor;
    }

    public void Write(IOutputBuffer buffer)
    {
        present(buffer);
    }

    public void Write(ReadOnlySpan<char> text)
    {
        // Escape sequences mean nothing to a screen drawn from cells.
    }

    public void Suspend()
    {
        // There is no process to suspend.
    }

    public string GetLastOutput()
    {
        return string.Empty;
    }

    public string ToAnsi(IOutputBuffer buffer)
    {
        return string.Empty;
    }

    public void Dispose()
    {
        // Nothing is held.
    }
}
