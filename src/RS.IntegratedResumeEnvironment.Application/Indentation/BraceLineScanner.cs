namespace RS.IntegratedResumeEnvironment.Application.Indentation;

internal sealed class BraceLineScanner(string line, IndentRules rules, BraceState state)
{
    private readonly List<bool> _opened = [];
    private int _leading;
    private bool _dropped;
    private bool _code;
    private char _quote = state.Template ? '`' : '\0';
    private int _index;

    public BraceScan Scan()
    {
        bool startsInComment = state.Comment;
        _index = 0;
        while (_index < line.Length && Step())
        {
            _index++;
        }

        state.Template = _quote is '`';
        return new BraceScan(_leading, startsInComment);
    }

    private static T PopOrDefault<T>(List<T> list, T fallback)
    {
        if (list is [])
        {
            return fallback;
        }

        T last = list[^1];
        list.RemoveAt(list.Count - 1);
        return last;
    }

    private bool Step()
    {
        char current = line[_index];
        if (state.Comment)
        {
            StepComment();
            return true;
        }

        if (_quote is not '\0')
        {
            StepQuoted(current);
            return true;
        }

        return StepCode(current);
    }

    private bool StartsAt(string token)
    {
        return string.CompareOrdinal(line, _index, token, 0, token.Length) is 0;
    }

    private void StepComment()
    {
        if (!StartsAt("*/"))
        {
            return;
        }

        state.Comment = false;
        _index++;
    }

    private void StepQuoted(char current)
    {
        if (current is '\\')
        {
            _index++;
            return;
        }

        if (current != _quote)
        {
            return;
        }

        _quote = '\0';
    }

    private bool StepCode(char current)
    {
        if (StartsAt("/*"))
        {
            state.Comment = true;
            _index++;
            return true;
        }

        if (IsLineComment(current))
        {
            return false;
        }

        StepToken(current);
        return true;
    }

    private void StepToken(char current)
    {
        if (current is '"' or '\'' or '`')
        {
            _quote = current;
            _code = true;
            return;
        }

        if (current is '{' or '[' or '(')
        {
            Open();
            return;
        }

        if (current is '}' or ']' or ')')
        {
            Close();
            return;
        }

        _code = _code || (!char.IsWhiteSpace(current) && current is not (',' or ';'));
    }

    private bool IsLineComment(char current)
    {
        bool hash = rules.HashComments && current is '#' && (_index + 1 >= line.Length || line[_index + 1] is not '[');
        return StartsAt("//") || hash;
    }

    private void Open()
    {
        int level = _opened.Contains(true) ? 0 : 1;
        state.Levels.Add(level);
        _opened.Add(level is 1);
        _code = true;
    }

    private void Close()
    {
        int level = PopOrDefault(state.Levels, fallback: 0);
        PopOrDefault(_opened, fallback: false);
        if (_code)
        {
            return;
        }

        if (!_dropped)
        {
            _leading += level;
        }

        _dropped = _dropped || level is 1;
    }
}
