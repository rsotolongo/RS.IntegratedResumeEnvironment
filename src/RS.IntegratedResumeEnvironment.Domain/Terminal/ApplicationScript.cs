using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Domain.Terminal;

/// <summary>
/// The scripted commands of one application.
/// </summary>
/// <param name="Application">Folder name of the application.</param>
/// <param name="Name">Display name of the application.</param>
/// <param name="Commands">The scripted commands.</param>
public sealed record ApplicationScript(string Application, string Name, IReadOnlyList<CommandScript> Commands)
{
    /// <summary>
    /// The formats offered by the application's result dialog.
    /// </summary>
    public IReadOnlyList<string> DownloadFormats { get; init; } = [];

    /// <summary>
    /// Languages offered by the application's result dialog.
    /// </summary>
    public IReadOnlyList<Locale> Locales { get; init; } = [];

    /// <summary>
    /// Finds a command by the exact text typed.
    /// </summary>
    /// <param name="input">The typed text.</param>
    /// <returns>The command, or <see langword="null"/>.</returns>
    public CommandScript? Find(string input)
    {
        return Commands.FirstOrDefault(command => string.Equals(command.Input, input, StringComparison.Ordinal));
    }
}
