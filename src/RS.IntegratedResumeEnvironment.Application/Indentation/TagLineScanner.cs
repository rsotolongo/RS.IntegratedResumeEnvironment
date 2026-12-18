using System.Text.RegularExpressions;

namespace RS.IntegratedResumeEnvironment.Application.Indentation;

internal sealed class TagLineScanner(IndentRules rules, TagState state)
{
    private static readonly HashSet<string> VoidElements = new(["META", "LINK", "BR", "HR", "IMG", "INPUT", "SOURCE", "BASE"], StringComparer.Ordinal);

    private int _depth;

    public (int Depth, int Closing) Scan(string line, int depth)
    {
        _depth = depth;
        bool startsInTag = state.OpenName is not null;
        int closing = line.StartsWith("</", StringComparison.Ordinal) || (startsInTag && IndentPatterns.TagEnd.IsMatch(line)) ? 1 : 0;
        foreach (Match match in IndentPatterns.TagToken.Matches(line))
        {
            Apply(match.Value);
        }

        return (Math.Max(0, _depth), closing);
    }

    private void Apply(string token)
    {
        if (state.Comment)
        {
            state.Comment = token is not "-->";
            return;
        }

        if (state.Quote.Length > 0)
        {
            state.Quote = string.Equals(token, state.Quote, StringComparison.Ordinal) ? string.Empty : state.Quote;
            return;
        }

        if (state.Declaration)
        {
            state.Declaration = token is not ("?>" or ">");
            return;
        }

        if (state.OpenName is null)
        {
            ApplyOutsideTag(token);
            return;
        }

        ApplyInsideTag(token, state.OpenName);
    }

    private void ApplyInsideTag(string token, string name)
    {
        if (token is "\"" or "'")
        {
            state.Quote = token;
            return;
        }

        if (token is "/>")
        {
            _depth--;
            state.OpenName = null;
            return;
        }

        if (token is not ">")
        {
            return;
        }

        CloseStartTag(name);
    }

    private void CloseStartTag(string name)
    {
        state.OpenName = null;
        if (rules.VoidElements && VoidElements.Contains(name))
        {
            _depth--;
            return;
        }

        state.Embedded = name is "SCRIPT" or "STYLE" ? name : state.Embedded;
    }

    private void ApplyOutsideTag(string token)
    {
        if (token is "<!--")
        {
            state.Comment = true;
            return;
        }

        if (token is "<?" or "<!")
        {
            state.Declaration = true;
            return;
        }

        if (token.StartsWith("</", StringComparison.Ordinal))
        {
            _depth--;
            return;
        }

        if (!token.StartsWith('<'))
        {
            return;
        }

        state.OpenName = token[1..].ToUpperInvariant();
        _depth++;
    }
}
