using System.Text.RegularExpressions;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Styling;

internal static partial class SyntaxHighlighter
{
    private static readonly HashSet<string> CommonKeywords = new(
        [
            "if", "else", "for", "foreach", "while", "do", "switch", "case", "break", "continue", "return", "try", "catch", "finally", "throw",
            "new", "class", "interface", "struct", "enum", "namespace", "using", "import", "export", "from", "function", "const", "let", "var",
            "public", "private", "protected", "internal", "static", "readonly", "async", "await", "null", "true", "false", "this", "extends",
            "implements", "def", "fn", "func", "package", "void", "int", "string", "bool", "end", "begin", "then", "procedure", "unit", "uses",
            "type", "record", "program", "in", "not", "and", "or", "select", "where", "resource", "variable", "module", "default",
        ],
        StringComparer.OrdinalIgnoreCase);

    private static readonly HashSet<string> HashCommentLanguages = new(["php", "python", "shell", "terraform", "prolog"], StringComparer.Ordinal);

    private static readonly HashSet<string> DashCommentLanguages = new(["asm", "pascal", "sql"], StringComparer.Ordinal);

    [GeneratedRegex(@"""(?:[^""\\]|\\.)*""?|'(?:[^'\\]|\\.)*'?|//.*|#.*|--.*|<!--.*|</?[A-Za-z][\w:-]*|\b\d[\w.]*\b|\b[A-Za-z_]\w*\b", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TokenPattern { get; }

    public static StyledLine Highlight(string line, string language)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (language is "text" or "markdown")
        {
            return StyledLine.Plain(line);
        }

        List<StyledSpan> spans = [];
        int position = 0;
        foreach (Match match in TokenPattern.Matches(line))
        {
            AddPlain(spans, line, position, match.Index);
            spans.Add(new StyledSpan(match.Value, StyleOf(match.Value, language)));
            position = match.Index + match.Length;
        }

        AddPlain(spans, line, position, line.Length);
        return new StyledLine(spans);
    }

    private static void AddPlain(List<StyledSpan> spans, string line, int from, int to)
    {
        if (to <= from)
        {
            return;
        }

        spans.Add(new StyledSpan(line[from..to], SpanStyle.Normal));
    }

    private static SpanStyle StyleOf(string token, string language)
    {
        if (IsComment(token, language))
        {
            return SpanStyle.Comment;
        }

        if (token[0] is '"' or '\'')
        {
            return SpanStyle.StringLiteral;
        }

        if (char.IsDigit(token[0]))
        {
            return SpanStyle.Number;
        }

        if (token[0] is '<')
        {
            return language is "html" ? SpanStyle.Keyword : SpanStyle.Normal;
        }

        return CommonKeywords.Contains(token) ? SpanStyle.Keyword : SpanStyle.Normal;
    }

    private static bool IsComment(string token, string language)
    {
        bool hash = token.StartsWith('#') && HashCommentLanguages.Contains(language);
        bool dash = token.StartsWith("--", StringComparison.Ordinal) && DashCommentLanguages.Contains(language);
        bool markup = token.StartsWith("<!--", StringComparison.Ordinal) && language is "html";
        return token.StartsWith("//", StringComparison.Ordinal) || hash || dash || markup;
    }
}
