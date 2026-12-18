namespace RS.IntegratedResumeEnvironment.Domain.Terminal;

/// <summary>
/// A scripted terminal command and its recorded output.
/// </summary>
/// <param name="Input">The text the user types.</param>
/// <param name="Description">What the command does.</param>
/// <param name="Output">Recorded output lines.</param>
/// <param name="OpensResultScreen">Whether finishing the command opens a result screen.</param>
/// <param name="IsDefault">Whether this is the application's default command.</param>
public sealed record CommandScript(
    string Input,
    string Description,
    IReadOnlyList<OutputLine> Output,
    bool OpensResultScreen,
    bool IsDefault);
