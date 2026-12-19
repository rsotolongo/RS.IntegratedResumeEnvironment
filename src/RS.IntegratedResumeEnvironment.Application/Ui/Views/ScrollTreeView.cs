using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Views;

internal sealed class ScrollTreeView : TreeView, IScrollSource
{
    private const int _wheelStep = 3;

    private ScrollState _published;

    public ScrollTreeView()
    {
        ViewportSettings &= ~(ViewportSettingsFlags.HasVerticalScrollBar | ViewportSettingsFlags.HasHorizontalScrollBar);
        DrawComplete += (_, _) => Publish();
    }

    public event EventHandler? Scrolled;

    public ScrollState State => new(ScrollOffsetVertical, Viewport.Height, GetContentSize().Height, ScrollOffsetHorizontal, Viewport.Width, GetContentWidth(visible: false));

    public void ScrollBy(int delta)
    {
        ScrollTo(ScrollOffsetVertical + delta);
    }

    public void ScrollTo(int top)
    {
        ScrollOffsetVertical = Math.Clamp(top, 0, Math.Max(0, GetContentSize().Height - Viewport.Height));
        SetNeedsDraw();
        Publish();
    }

    public void ScrollLeftBy(int delta)
    {
        ScrollLeftTo(ScrollOffsetHorizontal + delta);
    }

    public void ScrollLeftTo(int left)
    {
        ScrollOffsetHorizontal = Math.Clamp(left, 0, Math.Max(0, GetContentWidth(visible: false) - Viewport.Width));
        SetNeedsDraw();
        Publish();
    }

    protected override bool OnMouseEvent(Mouse me)
    {
        ArgumentNullException.ThrowIfNull(me);
        if (!me.IsWheel)
        {
            return base.OnMouseEvent(me);
        }

        ScrollBy(me.Flags.HasFlag(MouseFlags.WheeledUp) ? -_wheelStep : _wheelStep);
        return true;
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
