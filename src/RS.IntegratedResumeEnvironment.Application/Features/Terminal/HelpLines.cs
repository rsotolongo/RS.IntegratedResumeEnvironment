using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Application.Features.Terminal;

internal static class HelpLines
{
    public static List<OutputLine> For(ApplicationScript script)
    {
        List<(string Name, string Description)> rows =
        [
            ("clear", "Clear the terminal."),
            ("help", "List the available commands."),
            .. script.Commands.Select(static command => (command.Input, command.Description)),
        ];
        int width = rows.Max(static row => row.Name.Length) + 2;
        List<OutputLine> lines = [Plain(string.Empty), new OutputLine([Span("Available commands", style: "bold")]), Plain(string.Empty)];
        lines.AddRange(rows.Select(row => new OutputLine([Span(row.Name.PadRight(width), style: "cyan"), Span(row.Description, style: null)])));
        return lines;
    }

    private static OutputLine Plain(string text)
    {
        return new OutputLine([Span(text, style: null)]);
    }

    private static OutputSpan Span(string text, string? style)
    {
        return new OutputSpan(text, style is "cyan" ? style : null, Background: null, Bold: style is "bold", Dim: false);
    }
}
