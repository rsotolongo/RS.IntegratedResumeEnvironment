using System.Drawing;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Views;

internal sealed class ScrollListView : ListView, IScrollSource
{
    private const int _wheelStep = 3;

    private ScrollState _published;

    public ScrollListView()
    {
        ViewportSettings &= ~(ViewportSettingsFlags.HasVerticalScrollBar | ViewportSettingsFlags.HasHorizontalScrollBar);
        ViewportChanged += (_, _) => Publish();
    }

    public event EventHandler? Scrolled;

    public ScrollState State => new(Viewport.Y, Viewport.Height, GetContentSize().Height, Viewport.X, Viewport.Width, GetContentSize().Width);

    public void ScrollBy(int delta)
    {
        ScrollTo(Viewport.Y + delta);
    }

    public void ScrollTo(int top)
    {
        ScrollViewportTo(new Point(Viewport.X, Math.Clamp(top, 0, Math.Max(0, GetContentSize().Height - Viewport.Height))));
    }

    public void ScrollLeftBy(int delta)
    {
        ScrollLeftTo(Viewport.X + delta);
    }

    public void ScrollLeftTo(int left)
    {
        ScrollViewportTo(new Point(Math.Clamp(left, 0, Math.Max(0, GetContentSize().Width - Viewport.Width)), Viewport.Y));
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

    private void ScrollViewportTo(Point origin)
    {
        Viewport = Viewport with { Location = origin };
        SetNeedsDraw();
        Publish();
    }

    private void Publish()
    {
        ScrollState state = State;
        if (state == _published)
        {
            return;
        }

        _published = state;
        Scrolled?.Invoke(this, EventArgs.Empty);
    }
}
