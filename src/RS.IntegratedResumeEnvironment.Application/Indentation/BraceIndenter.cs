namespace RS.IntegratedResumeEnvironment.Application.Indentation;

internal static class BraceIndenter
{
    public static List<string> Indent(IReadOnlyList<string> lines, IndentRules rules)
    {
        BraceState state = new();
        List<string> result = new(lines.Count);
        foreach (string raw in lines)
        {
            result.Add(IndentLine(raw.Trim(), rules, state));
        }

        return result;
    }

    public static string Pad(string unit, int level)
    {
        return string.Concat(Enumerable.Repeat(unit, Math.Max(0, level)));
    }

    private static string IndentLine(string line, IndentRules rules, BraceState state)
    {
        if (line.Length is 0)
        {
            return string.Empty;
        }

        bool continues = rules.Continuation && !state.Comment && IndentPatterns.ContinuationStart.IsMatch(line);
        int before = BeginLine(state, continues);
        BraceScan scan = new BraceLineScanner(line, rules, state).Scan();
        int chain = state.ChainFrom is null ? 0 : 1;
        int nested = continues && state.ChainHung ? 1 : 0;
        int level = Math.Max(0, before - scan.Leading) + chain + nested;
        bool flush = !rules.HashComments && !scan.StartsInComment && line.StartsWith('#');
        string continuationPad = scan.StartsInComment && line.StartsWith('*') ? " " : string.Empty;
        string pad = flush ? string.Empty : Pad(rules.Unit, level) + continuationPad;
        state.ChainSettled = state.ChainFrom is not null && state.Depth <= state.ChainFrom;
        state.Hanging = rules.Hang && IndentPatterns.HangingEnd.IsMatch(line) && state.Depth <= before;
        return pad + line;
    }

    private static int BeginLine(BraceState state, bool continues)
    {
        if (state.ChainSettled && !continues)
        {
            state.ChainFrom = null;
        }

        state.ChainSettled = false;
        int before = state.Depth;
        bool hung = state.Hanging;
        state.Hanging = false;
        if ((continues || hung) && state.ChainFrom is null)
        {
            state.ChainFrom = before;
            state.ChainHung = hung;
        }

        return before;
    }
}
