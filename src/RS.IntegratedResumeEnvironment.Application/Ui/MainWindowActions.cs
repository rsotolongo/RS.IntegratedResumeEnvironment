namespace RS.IntegratedResumeEnvironment.Application.Ui;

internal sealed record MainWindowActions(
    Action OpenFolder,
    Action CloseFolder,
    Action Exit,
    Action Run,
    Action FocusTerminal,
    Action DarkTheme,
    Action LightTheme,
    Action English,
    Action Spanish,
    Action About,
    Action Links);
