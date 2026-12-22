using System.Drawing;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Views;

internal interface IScrollSource
{
    event EventHandler? Scrolled;

    ScrollState State { get; }

    Rectangle Frame { get; }

    void ScrollBy(int delta);

    void ScrollTo(int top);

    void ScrollLeftBy(int delta);

    void ScrollLeftTo(int left);
}
