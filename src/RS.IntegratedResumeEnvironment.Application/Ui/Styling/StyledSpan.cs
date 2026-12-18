using Terminal.Gui.Drawing;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Styling;

internal sealed record StyledSpan(string Text, SpanStyle Style, ColorName16? Background = null);
