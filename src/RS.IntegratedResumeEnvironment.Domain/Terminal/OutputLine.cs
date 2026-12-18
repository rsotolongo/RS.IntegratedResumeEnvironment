namespace RS.IntegratedResumeEnvironment.Domain.Terminal;

/// <summary>
/// One line of terminal output made of spans.
/// </summary>
public sealed record OutputLine(
    IReadOnlyList<OutputSpan> Spans);
