namespace RS.IntegratedResumeEnvironment.Tui.Views;

internal sealed class CommandEnteredEventArgs(string input) : EventArgs
{
    public string Input { get; } = input;
}
