using System.Drawing;
using RS.IntegratedResumeEnvironment.Tui.Styling;
using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;

namespace RS.IntegratedResumeEnvironment.Tui.Views;

internal class BorlandFrame : View
{
    private const int _closeBoxStart = 2;
    private const int _closeBoxEnd = 4;

    private IScrollSource? _scroll;

    public BorlandFrame(string frameScheme, string bodyScheme)
    {
        SchemeName = frameScheme;
        CanFocus = true;
        TabStop = TabBehavior.NoStop;
        Body = new View { X = 1, Y = 1, Width = Dim.Fill(1), Height = Dim.Fill(1), SchemeName = bodyScheme, CanFocus = true, TabStop = TabBehavior.NoStop };
        Add(Body);
    }

    public event EventHandler? CloseRequested;

    public View Body { get; }

    public View? FocusTarget { get; protected set; }

    public string Caption { get; private set; } = string.Empty;

    public void AttachScroll(IScrollSource view)
    {
        ArgumentNullException.ThrowIfNull(view);
        _scroll = view;
        view.Scrolled += (_, _) => SetNeedsDraw();
    }

    public void SetCaption(string caption)
    {
        Caption = caption;
        SetNeedsDraw();
    }

    public void ApplyScheme(string frameScheme, string bodyScheme)
    {
        SchemeName = frameScheme;
        Body.SchemeName = bodyScheme;
        SetNeedsDraw();
    }

    protected override bool OnMouseEvent(Mouse mouse)
    {
        ArgumentNullException.ThrowIfNull(mouse);
        if (mouse.Position is not { } position)
        {
            return base.OnMouseEvent(mouse);
        }

        bool released = mouse.Flags.HasFlag(MouseFlags.LeftButtonClicked) || mouse.Flags.HasFlag(MouseFlags.LeftButtonReleased);
        bool onCloseBox = position.Y is 0 && position.X >= _closeBoxStart && position.X <= _closeBoxEnd;
        if (onCloseBox && released)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
            return true;
        }

        return (mouse.Flags.HasFlag(MouseFlags.LeftButtonPressed) && ScrollByMouse(position)) || base.OnMouseEvent(mouse);
    }

    protected override bool OnDrawingContent(DrawContext? context)
    {
        int width = Viewport.Width;
        int height = Viewport.Height;
        if (width < 4 || height < 2)
        {
            return true;
        }

        SetAttributeForRole(VisualRole.Normal);
        DrawBorder(width, height);
        DrawCloseBox();
        SetAttribute(TextAttribute());
        DrawCaption(width);
        DrawScrollBars(width, height);
        return true;
    }

    private static int TargetTop(int y, ScrollState state, Rectangle bar)
    {
        int rows = bar.Height - 2;
        int offset = y - bar.Top - 1;
        int maxTop = state.Total - state.Visible;
        return y switch
        {
            _ when y == bar.Top => state.Top - 1,
            _ when y == bar.Bottom - 1 => state.Top + 1,
            _ when rows > 1 && offset >= 0 && offset < rows => offset * maxTop / (rows - 1),
            _ => state.Top,
        };
    }

    private static int TargetLeft(int x, ScrollState state, int width)
    {
        int columns = width - 4;
        int maxLeft = state.TotalWidth - state.ViewWidth;
        return x switch
        {
            1 => state.Left - 1,
            _ when x == width - 2 => state.Left + 1,
            _ when columns > 1 && x >= 2 && x < 2 + columns => (x - 2) * maxLeft / (columns - 1),
            _ => state.Left,
        };
    }

    private static int ThumbIndex(int offset, int range, int track)
    {
        return range <= 0 ? 0 : ((2 * offset * (track - 1)) + range) / (2 * range);
    }

    // White text on a grey dialog is below 4.5:1, so its title and brackets are black. The frame lines stay white.
    private Terminal.Gui.Drawing.Attribute TextAttribute()
    {
        Terminal.Gui.Drawing.Attribute normal = GetAttributeForRole(VisualRole.Normal);
        return normal.Background == Vga.Gray ? new Terminal.Gui.Drawing.Attribute(in Vga.Black, in Vga.Gray) : normal;
    }

    private bool ScrollByMouse(Point position)
    {
        if (_scroll is not { } view)
        {
            return false;
        }

        ScrollState state = view.State;
        return ScrollVertically(view, state, position) || ScrollHorizontally(view, state, position);
    }

    private bool ScrollVertically(IScrollSource view, ScrollState state, Point position)
    {
        Rectangle bar = VerticalBarOf(view);
        if (!bar.Contains(position) || state.Total <= state.Visible)
        {
            return false;
        }

        view.ScrollTo(TargetTop(position.Y, state, bar));
        return true;
    }

    // The right border beside the scrolled view only, which may not fill the body.
    private Rectangle VerticalBarOf(IScrollSource view)
    {
        return new Rectangle(Viewport.Width - 1, Body.Frame.Y + view.Frame.Y, 1, view.Frame.Height);
    }

    private bool ScrollHorizontally(IScrollSource view, ScrollState state, Point position)
    {
        if (position.Y != Viewport.Height - 1 || state.TotalWidth <= state.ViewWidth)
        {
            return false;
        }

        view.ScrollLeftTo(TargetLeft(position.X, state, Viewport.Width));
        return true;
    }

    private void DrawBorder(int width, int height)
    {
        Move(0, 0);
        AddStr("╔" + new string('═', width - 2) + "╗");
        for (int row = 1; row < height - 1; row++)
        {
            Move(0, row);
            AddStr("║");
            Move(width - 1, row);
            AddStr("║");
        }

        Move(0, height - 1);
        AddStr("╚" + new string('═', width - 2) + "╝");
    }

    private void DrawCloseBox()
    {
        Terminal.Gui.Drawing.Attribute text = TextAttribute();
        Terminal.Gui.Drawing.Color mark = text.Background == Vga.Blue ? Vga.BrightGreen : Vga.DarkGreen;
        SetAttribute(text);
        Move(2, 0);
        AddStr("[");
        SetAttribute(new Terminal.Gui.Drawing.Attribute(in mark, text.Background));
        AddStr("■");
        SetAttribute(text);
        AddStr("]");
    }

    private void DrawCaption(int width)
    {
        if (Caption.Length is 0)
        {
            return;
        }

        string text = " " + Caption + " ";
        int room = width - 14;
        if (text.Length > room)
        {
            text = room > 2 ? text[..(room - 1)] + " " : string.Empty;
        }

        Move((width - text.Length) / 2, 0);
        AddStr(text);
    }

    private void DrawScrollBars(int width, int height)
    {
        if (_scroll is not { } view || height < 6 || width < 8)
        {
            return;
        }

        ScrollState state = view.State;
        DrawVerticalBar(VerticalBarOf(view), state);
        DrawHorizontalBar(width, height, state);
    }

    private void DrawVerticalBar(Rectangle bar, ScrollState state)
    {
        if (state.Total <= state.Visible || bar.Height < 3)
        {
            return;
        }

        int rows = bar.Height - 2;
        Terminal.Gui.Drawing.Attribute track = new(in Vga.Cyan, in Vga.Blue);
        Terminal.Gui.Drawing.Attribute control = new(in Vga.Blue, in Vga.Cyan);
        SetAttribute(track);
        for (int row = 0; row < rows; row++)
        {
            Move(bar.X, bar.Top + 1 + row);
            AddStr("▒");
        }

        SetAttribute(control);
        Move(bar.X, bar.Top);
        AddStr("▲");
        Move(bar.X, bar.Bottom - 1);
        AddStr("▼");
        Move(bar.X, bar.Top + 1 + ThumbIndex(state.Top, state.Total - state.Visible, rows));
        AddStr("■");
    }

    private void DrawHorizontalBar(int width, int height, ScrollState state)
    {
        if (state.TotalWidth <= state.ViewWidth)
        {
            return;
        }

        int columns = width - 4;
        Terminal.Gui.Drawing.Attribute track = new(in Vga.Cyan, in Vga.Blue);
        Terminal.Gui.Drawing.Attribute control = new(in Vga.Blue, in Vga.Cyan);
        SetAttribute(track);
        for (int column = 0; column < columns; column++)
        {
            Move(2 + column, height - 1);
            AddStr("▒");
        }

        SetAttribute(control);
        Move(1, height - 1);
        AddStr("◄");
        Move(width - 2, height - 1);
        AddStr("►");
        Move(2 + ThumbIndex(state.Left, state.TotalWidth - state.ViewWidth, columns), height - 1);
        AddStr("■");
    }
}
