using RS.IntegratedResumeEnvironment.Application.Ui.Styling;
using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Views;

internal sealed class ScrollTextView : View
{
    private const int _wheelStep = 3;

    private IReadOnlyList<StyledLine> _lines = [];
    private int _top;

    public ScrollTextView()
    {
        CanFocus = true;
    }

    public IReadOnlyList<StyledLine> Lines
    {
        get => _lines;
        set
        {
            _lines = value;
            _top = 0;
            SetNeedsDraw();
        }
    }

    public void Append(StyledLine line)
    {
        _lines = [.. _lines, line];
        ScrollToEnd();
    }

    public void ScrollToEnd()
    {
        _top = Math.Max(0, _lines.Count - Viewport.Height);
        SetNeedsDraw();
    }

    protected override bool OnDrawingContent(DrawContext? context)
    {
        int width = Viewport.Width;
        for (int row = 0; row < Viewport.Height; row++)
        {
            SetAttributeForRole(VisualRole.Normal);
            Move(0, row);
            AddStr(new string(' ', width));
            int index = _top + row;
            if (index < _lines.Count)
            {
                DrawLine(row, _lines[index], width);
            }
        }

        return true;
    }

    protected override bool OnKeyDown(Key key)
    {
        int? step = StepFor(key);
        if (step is null)
        {
            return base.OnKeyDown(key);
        }

        ScrollBy(step.Value);
        return true;
    }

    protected override bool OnMouseEvent(Mouse mouse)
    {
        ArgumentNullException.ThrowIfNull(mouse);
        if (!mouse.IsWheel)
        {
            return base.OnMouseEvent(mouse);
        }

        ScrollBy(mouse.Flags.HasFlag(MouseFlags.WheeledUp) ? -_wheelStep : _wheelStep);
        return true;
    }

    private int? StepFor(Key key)
    {
        if (key == Key.CursorDown)
        {
            return 1;
        }

        if (key == Key.CursorUp)
        {
            return -1;
        }

        if (key == Key.PageDown)
        {
            return Math.Max(1, Viewport.Height - 1);
        }

        if (key == Key.PageUp)
        {
            return -Math.Max(1, Viewport.Height - 1);
        }

        if (key == Key.Home)
        {
            return -_lines.Count;
        }

        if (key != Key.End)
        {
            return null;
        }

        return _lines.Count;
    }

    private void ScrollBy(int delta)
    {
        int maxTop = Math.Max(0, _lines.Count - Viewport.Height);
        _top = Math.Clamp(_top + delta, 0, maxTop);
        SetNeedsDraw();
    }

    private void DrawLine(int row, StyledLine line, int width)
    {
        Move(0, row);
        int used = 0;
        foreach (StyledSpan span in line.Spans)
        {
            if (used >= width)
            {
                return;
            }

            string text = span.Text.Length > width - used ? span.Text[..(width - used)] : span.Text;
            SetAttribute(SpanPalette.Resolve(this, span));
            AddStr(text);
            used += text.Length;
        }
    }
}
