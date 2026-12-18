namespace RS.IntegratedResumeEnvironment.Application.Indentation;

internal static class Indenter
{
    public static IReadOnlyList<string> Reindent(string fileName, IReadOnlyList<string> lines)
    {
        IndentRules? rules = IndentRulesTable.ForFile(fileName);
        if (rules is null)
        {
            return lines;
        }

        return rules.Family switch
        {
            IndentFamily.Braces => BraceIndenter.Indent(lines, rules),
            IndentFamily.Tags => TagIndenter.Indent(lines, rules),
            IndentFamily.Pascal => PascalIndenter.Indent(lines, rules.Unit),
            _ => lines,
        };
    }
}
