using Terminal.Gui.Input;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Views;

internal sealed record StatusKey(Key Key, string Label, string Text, Action Run)
{
    public int Width => Label.Length + 1 + Text.Length;
}
