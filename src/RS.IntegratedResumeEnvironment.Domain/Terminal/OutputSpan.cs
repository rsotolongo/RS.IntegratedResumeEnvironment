namespace RS.IntegratedResumeEnvironment.Domain.Terminal;

/// <summary>
/// A run of terminal output text with optional styling.
/// </summary>
public sealed record OutputSpan(
    string Text,
    string? Color,
    string? Background,
    bool Bold,
    bool Dim);
