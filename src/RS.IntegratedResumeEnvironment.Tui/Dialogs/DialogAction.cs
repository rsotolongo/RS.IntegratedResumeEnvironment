namespace RS.IntegratedResumeEnvironment.Tui.Dialogs;

internal sealed record DialogAction(string Label, Action Run, bool CloseAfter = false);
