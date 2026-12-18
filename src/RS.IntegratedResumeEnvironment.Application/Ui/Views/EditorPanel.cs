using RS.IntegratedResumeEnvironment.Application.Ui.Styling;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Views;

internal sealed class EditorPanel : FrameView
{
    public EditorPanel()
    {
        Title = "Editor";
        BorderStyle = LineStyle.Double;
        Add(Surface);
    }

    private ScrollTextView Surface { get; } = new() { X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill() };

    public void Show(string fileName, IReadOnlyList<StyledLine> lines)
    {
        Title = fileName;
        Surface.Lines = lines;
    }

    public void Clear()
    {
        Title = "Editor";
        Surface.Lines = [];
    }
}
