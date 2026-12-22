namespace RS.IntegratedResumeEnvironment.Console.Ui.Views;

internal sealed class CommandEnteredEventArgs(string input) : EventArgs
{
    public string Input { get; } = input;
}
