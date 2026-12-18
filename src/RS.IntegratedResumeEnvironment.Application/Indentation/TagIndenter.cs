namespace RS.IntegratedResumeEnvironment.Application.Indentation;

internal static class TagIndenter
{
    private static readonly IndentRules EmbeddedRules = new(IndentFamily.Braces, "  ");

    public static List<string> Indent(IReadOnlyList<string> lines, IndentRules rules)
    {
        TagState state = new();
        int depth = 0;
        List<string> result = new(lines.Count);
        foreach (string raw in lines)
        {
            string line = raw.Trim();
            string pad;
            (pad, depth) = line.Length is 0 ? (string.Empty, depth) : IndentLine(line, rules, state, depth);
            result.Add(line.Length is 0 ? string.Empty : pad + line);
        }

        return result;
    }

    private static (string Pad, int Depth) IndentLine(string line, IndentRules rules, TagState state, int depth)
    {
        if (state.Embedded is not null && !line.StartsWith("</", StringComparison.Ordinal))
        {
            return (EmbeddedPad(line, rules, state, depth), depth);
        }

        if (state.Embedded is not null)
        {
            state.Embedded = null;
            state.Braces = new BraceState();
        }

        (int next, int closing) = new TagLineScanner(rules, state).Scan(line, depth);
        return (BraceIndenter.Pad(rules.Unit, depth - closing), next);
    }

    private static string EmbeddedPad(string line, IndentRules rules, TagState state, int depth)
    {
        int before = state.Braces.Depth;
        BraceScan scan = new BraceLineScanner(line, EmbeddedRules, state.Braces).Scan();
        int baseLevel = rules.FlushEmbedded ? 0 : depth;
        string continuationPad = scan.StartsInComment && line.StartsWith('*') ? " " : string.Empty;
        return BraceIndenter.Pad(rules.Unit, baseLevel + Math.Max(0, before - scan.Leading)) + continuationPad;
    }
}
