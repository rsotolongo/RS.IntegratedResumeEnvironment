using System.Drawing;
using RS.IntegratedResumeEnvironment.Application.Rendering;
using RS.IntegratedResumeEnvironment.Tui.Styling;
using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;

namespace RS.IntegratedResumeEnvironment.Tui.Views;

internal sealed class ScrollTextView : View, IScrollSource
{
    private const int _wheelStep = 3;

    private IReadOnlyList<StyledLine> _lines = [];
    private int _top;
    private int _left;
    private TextPosition? _anchor;
    private TextPosition? _caret;
    private bool _dragging;
    private ScrollState _published;

    public ScrollTextView()
    {
        CanFocus = true;
    }

    public event EventHandler? Scrolled;

    public IReadOnlyList<StyledLine> Lines
    {
        get => _lines;
        set
        {
            _lines = value;
            _top = 0;
            _left = 0;
            ClearSelection();
            SetNeedsDraw();
            PublishScroll();
        }
    }

    public ScrollState State => new(_top, Viewport.Height, _lines.Count, _left, Viewport.Width, WidestLine());

    public void Append(StyledLine line)
    {
        _lines = [.. _lines, line];
        ScrollToEnd();
    }

    public void ScrollToEnd()
    {
        _top = Math.Max(0, _lines.Count - Viewport.Height);
        SetNeedsDraw();
        PublishScroll();
    }

    public void ScrollBy(int delta)
    {
        ScrollTo(_top + delta);
    }

    public void ScrollLeftBy(int delta)
    {
        ScrollLeftTo(_left + delta);
    }

    public void ScrollLeftTo(int left)
    {
        _left = Math.Clamp(left, 0, Math.Max(0, WidestLine() - Viewport.Width));
        SetNeedsDraw();
        PublishScroll();
    }

    public void ScrollTo(int top)
    {
        _top = Math.Clamp(top, 0, Math.Max(0, _lines.Count - Viewport.Height));
        SetNeedsDraw();
        PublishScroll();
    }

    // The whole line shown on a row, including what is scrolled out of view.
    public string LineAt(int row)
    {
        int index = _top + row;
        return index >= 0 && index < _lines.Count ? PlainText(index) : string.Empty;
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
                DrawSelection(row, index);
            }
        }

        PublishScroll();
        return true;
    }

    protected override bool OnKeyDown(Key key)
    {
        if (key == Key.C.WithCtrl || key == Key.A.WithCtrl)
        {
            return key == Key.A.WithCtrl ? SelectAndHandle() : CopySelection();
        }

        if (key == Key.CursorLeft || key == Key.CursorRight)
        {
            ScrollLeftBy(key == Key.CursorLeft ? -1 : 1);
            return true;
        }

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
        if (mouse.IsWheel)
        {
            ScrollBy(mouse.Flags.HasFlag(MouseFlags.WheeledUp) ? -_wheelStep : _wheelStep);
            return true;
        }

        if (mouse.Position is not { } position || _lines.Count is 0)
        {
            return base.OnMouseEvent(mouse);
        }

        return mouse.Flags.HasFlag(MouseFlags.LeftButtonPressed) ? Drag(position) : EndDrag(mouse);
    }

    private bool Drag(Point position)
    {
        SetFocus();
        TextPosition at = TextAt(position);
        if (!_dragging)
        {
            _dragging = true;
            _anchor = at;
        }

        _caret = at;
        SetNeedsDraw();
        return true;
    }

    private bool EndDrag(Mouse mouse)
    {
        if (!mouse.Flags.HasFlag(MouseFlags.LeftButtonReleased) && !mouse.Flags.HasFlag(MouseFlags.LeftButtonClicked))
        {
            return base.OnMouseEvent(mouse);
        }

        _dragging = false;
        return _anchor != _caret || ClearAndHandle();
    }

    private int WidestLine()
    {
        int widest = 0;
        for (int index = 0; index < _lines.Count; index++)
        {
            widest = Math.Max(widest, PlainText(index).Length);
        }

        return widest;
    }

    private void PublishScroll()
    {
        ScrollState state = State;
        if (state == _published)
        {
            return;
        }

        _published = state;
        Scrolled?.Invoke(this, EventArgs.Empty);
    }

    private TextPosition TextAt(Point position)
    {
        int line = Math.Clamp(_top + position.Y, 0, _lines.Count - 1);
        return new TextPosition(line, Math.Clamp(position.X + _left, 0, PlainText(line).Length));
    }

    private string PlainText(int index)
    {
        return string.Concat(_lines[index].Spans.Select(static span => span.Text));
    }

    private bool ClearAndHandle()
    {
        ClearSelection();
        return true;
    }

    private void ClearSelection()
    {
        _anchor = null;
        _caret = null;
        _dragging = false;
        SetNeedsDraw();
    }

    private void SelectAll()
    {
        if (_lines.Count is 0)
        {
            return;
        }

        _anchor = new TextPosition(0, 0);
        _caret = new TextPosition(_lines.Count - 1, PlainText(_lines.Count - 1).Length);
        SetNeedsDraw();
    }

    private bool CopySelection()
    {
        if (_anchor is not { } anchor || _caret is not { } caret || anchor == caret)
        {
            return false;
        }

        TextPosition start = anchor.IsAfter(caret) ? caret : anchor;
        TextPosition end = anchor.IsAfter(caret) ? anchor : caret;
        List<string> rows = [];
        for (int line = start.Line; line <= end.Line; line++)
        {
            string text = PlainText(line);
            int from = line == start.Line ? start.Column : 0;
            int to = line == end.Line ? end.Column : text.Length;
            rows.Add(text[from..Math.Max(from, to)]);
        }

        App?.Clipboard?.TrySetClipboardData(string.Join('\n', rows));
        return true;
    }

    private (int From, int To)? SelectedColumns(int line)
    {
        if (_anchor is not { } anchor || _caret is not { } caret || anchor == caret)
        {
            return null;
        }

        TextPosition start = anchor.IsAfter(caret) ? caret : anchor;
        TextPosition end = anchor.IsAfter(caret) ? anchor : caret;
        if (line < start.Line || line > end.Line)
        {
            return null;
        }

        int length = PlainText(line).Length;
        return (line == start.Line ? start.Column : 0, line == end.Line ? Math.Min(end.Column, length) : length);
    }

    private void DrawSelection(int row, int line)
    {
        if (SelectedColumns(line) is not { } range || range.To <= range.From)
        {
            return;
        }

        int from = Math.Max(range.From, _left);
        int to = Math.Min(range.To, _left + Viewport.Width);
        if (to <= from)
        {
            return;
        }

        SetAttributeForRole(VisualRole.Focus);
        Move(from - _left, row);
        AddStr(PlainText(line)[from..to]);
    }

    private bool SelectAndHandle()
    {
        SelectAll();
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

    private void DrawLine(int row, StyledLine line, int width)
    {
        Move(0, row);
        int position = 0;
        foreach (StyledSpan span in line.Spans)
        {
            int skip = Math.Clamp(_left - position, 0, span.Text.Length);
            int room = width - Math.Max(0, position - _left);
            position += span.Text.Length;
            if (room <= 0)
            {
                return;
            }

            string text = span.Text[skip..];
            text = text.Length > room ? text[..room] : text;
            SetAttribute(SpanPalette.Resolve(this, span));
            AddStr(text);
        }
    }
}
