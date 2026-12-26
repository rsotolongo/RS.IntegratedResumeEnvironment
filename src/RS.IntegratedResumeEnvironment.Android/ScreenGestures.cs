using Android.Views;
using RS.IntegratedResumeEnvironment.Tui.Hosting;

namespace RS.IntegratedResumeEnvironment.Android;

// Tap clicks, double tap double clicks, a drag scrolls and a long press followed by a drag selects.
internal sealed class ScreenGestures(HostedTerminal terminal, Func<float, float, (int Column, int Row)> cellAt, Func<int> rowHeight)
    : GestureDetector.SimpleOnGestureListener
{
    private float _scrolled;
    private bool _selecting;

    public override bool OnDown(MotionEvent e)
    {
        _scrolled = 0;
        _selecting = false;
        return true;
    }

    public override bool OnSingleTapUp(MotionEvent e)
    {
        (int column, int row) = cellAt(e.GetX(), e.GetY());
        terminal.Tap(column, row);
        return true;
    }

    public override bool OnDoubleTap(MotionEvent e)
    {
        (int column, int row) = cellAt(e.GetX(), e.GetY());
        terminal.Tap(column, row, doubleTap: true);
        return true;
    }

    public override bool OnScroll(MotionEvent? e1, MotionEvent e2, float distanceX, float distanceY)
    {
        if (e1 is null)
        {
            return false;
        }

        _scrolled += distanceY;
        int lines = Convert.ToInt32(Math.Truncate(_scrolled / rowHeight()));
        if (lines is 0)
        {
            return true;
        }

        _scrolled -= lines * rowHeight();
        (int column, int row) = cellAt(e1.GetX(), e1.GetY());
        terminal.Scroll(column, row, lines);
        return true;
    }

    public override void OnLongPress(MotionEvent e)
    {
        _selecting = true;
        (int column, int row) = cellAt(e.GetX(), e.GetY());
        terminal.Select(column, row, SelectPhase.Start);
    }

    // The detector stops reporting movement after a long press, so the drag is followed here.
    public void Follow(MotionEvent e)
    {
        if (!_selecting || e.ActionMasked is not (MotionEventActions.Move or MotionEventActions.Up))
        {
            return;
        }

        (int column, int row) = cellAt(e.GetX(), e.GetY());
        _selecting = e.ActionMasked is MotionEventActions.Move;
        terminal.Select(column, row, _selecting ? SelectPhase.Move : SelectPhase.End);
    }
}
