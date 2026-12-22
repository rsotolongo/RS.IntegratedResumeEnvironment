namespace RS.IntegratedResumeEnvironment.Console.Ui;

internal sealed record MainWindowActions(
    Action OpenFolder,
    Action CloseFolder,
    Action Exit,
    Action Run,
    Action FocusTerminal,
    Action DarkTheme,
    Action LightTheme,
    Action About,
    Action Links);
