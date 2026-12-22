namespace RS.IntegratedResumeEnvironment.Console.Ui.Dialogs;

internal sealed record DialogAction(string Label, Action Run, bool CloseAfter = false);
