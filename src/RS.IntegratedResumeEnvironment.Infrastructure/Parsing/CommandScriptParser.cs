using System.Text.Json;
using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Parsing;

internal static class CommandScriptParser
{
    private const string _resultScreenInstruction = "showOutputDialog = true";

    public static IReadOnlyList<ApplicationScript> Parse(JsonElement scripts)
    {
        List<ApplicationScript> result = [];
        foreach (JsonElement item in scripts.EnumerateArray())
        {
            List<CommandScript> commands = [];
            foreach (JsonElement command in item.GetProperty("commands").EnumerateArray())
            {
                commands.Add(ParseCommand(command));
            }

            IReadOnlyList<string> formats = item.TryGetProperty("downloadFormats", out JsonElement downloads)
                ? [.. downloads.EnumerateArray().Select(static format => format.GetString() ?? string.Empty)]
                : [];
            result.Add(new ApplicationScript(Text(item, "application"), Text(item, "name"), commands) { DownloadFormats = formats });
        }

        return result;
    }

    private static CommandScript ParseCommand(JsonElement command)
    {
        List<OutputLine> lines = [];
        foreach (JsonElement line in command.GetProperty("output").EnumerateArray())
        {
            lines.Add(ParseLine(line));
        }

        bool opensResultScreen = command.TryGetProperty("instructions", out JsonElement instructions)
            && instructions.EnumerateArray().Any(static instruction => string.Equals(instruction.GetString(), _resultScreenInstruction, StringComparison.Ordinal));
        bool isDefault = command.TryGetProperty("default", out JsonElement flag) && flag.GetBoolean();
        return new CommandScript(Text(command, "input"), Text(command, "description"), lines, opensResultScreen, isDefault);
    }

    private static OutputLine ParseLine(JsonElement line)
    {
        if (line.ValueKind is JsonValueKind.String)
        {
            return new OutputLine([new OutputSpan(line.GetString() ?? string.Empty, Color: null, Background: null, Bold: false, Dim: false)]);
        }

        List<OutputSpan> spans = [];
        foreach (JsonElement span in line.EnumerateArray())
        {
            spans.Add(new OutputSpan(
                Text(span, "text"),
                OptionalText(span, "color"),
                OptionalText(span, "background"),
                Flag(span, "bold"),
                Flag(span, "dim")));
        }

        return new OutputLine(spans);
    }

    private static string Text(JsonElement element, string name)
    {
        return element.GetProperty(name).GetString() ?? string.Empty;
    }

    private static string? OptionalText(JsonElement element, string name)
    {
        return element.TryGetProperty(name, out JsonElement value) ? value.GetString() : null;
    }

    private static bool Flag(JsonElement element, string name)
    {
        return element.TryGetProperty(name, out JsonElement value) && value.GetBoolean();
    }
}
