using RS.IntegratedResumeEnvironment.Application.Rendering;
using RS.IntegratedResumeEnvironment.Console.Ui.Styling;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Console.Ui.Views;

internal sealed class EditorPanel : BorlandFrame
{
    public EditorPanel()
        : base(BorlandSchemes.Frame, BorlandSchemes.Desktop)
    {
        SetCaption("Editor");
        Body.Add(Surface);
        FocusTarget = Surface;
        AttachScroll(Surface);
    }

    public int TextWidth => Surface.Viewport.Width;

    private ScrollTextView Surface { get; } = new() { X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill() };

    public void Show(string fileName, IReadOnlyList<StyledLine> lines)
    {
        SetCaption(fileName);
        Surface.Lines = lines;
    }

    public void Clear()
    {
        SetCaption("Editor");
        Surface.Lines = [];
    }
}
