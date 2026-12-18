using System.Text;

namespace RS.IntegratedResumeEnvironment.Application.Indentation;

internal static class PascalIndenter
{
    private static readonly HashSet<string> Sections = new(["USES", "TYPE", "CONST", "VAR", "LABEL", "RESOURCESTRING", "THREADVAR"], StringComparer.Ordinal);

    private static readonly HashSet<string> Starters = new(
        [.. Sections, "PROCEDURE", "FUNCTION", "CONSTRUCTOR", "DESTRUCTOR", "OPERATOR", "BEGIN", "IMPLEMENTATION", "INTERFACE", "INITIALIZATION", "FINALIZATION"],
        StringComparer.Ordinal);

    private static readonly HashSet<string> Openers = new(["BEGIN", "TRY", "CASE", "REPEAT", "RECORD", "ASM", "OBJECT"], StringComparer.Ordinal);

    private static readonly HashSet<string> Closers = new(["END", "UNTIL"], StringComparer.Ordinal);

    private static readonly HashSet<string> Dedents = new(["END", "UNTIL", "FINALLY", "EXCEPT"], StringComparer.Ordinal);

    public static List<string> Indent(IReadOnlyList<string> lines, string unit)
    {
        PascalState state = new();
        List<string> result = new(lines.Count);
        foreach (string raw in lines)
        {
            result.Add(IndentLine(raw.Trim(), unit, state));
        }

        return result;
    }

    private static string IndentLine(string line, string unit, PascalState state)
    {
        if (line.Length is 0)
        {
            return string.Empty;
        }

        string[] words = Words(StripNonCode(line, state));
        string lead = words.Length > 0 ? words[0] : string.Empty;
        if (Starters.Contains(lead) && state.Depth is 0)
        {
            state.Declaration = Sections.Contains(lead) ? 1 : 0;
        }

        string pad = BraceIndenter.Pad(unit, LevelOf(lead, state));
        state.Depth = Math.Max(0, state.Depth + words.Count(Openers.Contains) - words.Count(Closers.Contains));
        if (state.Depth > 0 || lead is "BEGIN")
        {
            state.Declaration = 0;
        }

        return pad + line;
    }

    private static int LevelOf(string lead, PascalState state)
    {
        if (Dedents.Contains(lead))
        {
            return Math.Max(0, state.Depth - 1);
        }

        return Starters.Contains(lead) && state.Depth is 0 ? 0 : state.Depth + state.Declaration;
    }

    private static string[] Words(string code)
    {
        return [.. IndentPatterns.Word.Matches(code).Select(static match => match.Value.ToUpperInvariant())];
    }

    private static int IndexOrLength(string line, string token)
    {
        int index = line.IndexOf(token, StringComparison.Ordinal);
        return index < 0 ? line.Length : index;
    }

    private static string StripNonCode(string line, PascalState state)
    {
        int cut = Math.Min(IndexOrLength(line, "//"), IndexOrLength(line, "'"));
        StringBuilder code = new();
        foreach (char current in line[..cut])
        {
            if (state.InBlockComment)
            {
                state.InBlockComment = current is not '}';
            }
            else if (current is '{')
            {
                state.InBlockComment = true;
            }
            else
            {
                code.Append(current);
            }
        }

        return code.ToString();
    }
}
