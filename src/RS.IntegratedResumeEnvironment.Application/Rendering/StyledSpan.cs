namespace RS.IntegratedResumeEnvironment.Application.Rendering;

/// <summary>
/// A run of text with one style.
/// </summary>
/// <param name="Text">The text.</param>
/// <param name="Style">The foreground style.</param>
/// <param name="Background">The background colour, or none.</param>
public sealed record StyledSpan(string Text, SpanStyle Style, SpanStyle? Background = null);
