using System.Text.RegularExpressions;

namespace RS.IntegratedResumeEnvironment.Application.Indentation;

internal static partial class IndentPatterns
{
    [GeneratedRegex(@"(?:[^=!<>]=|=>)$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    public static partial Regex HangingEnd { get; }

    [GeneratedRegex(@"^(?:\?->|->|\?\?|&&|\|\||\? |: |\. |\.[A-Za-z_])", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    public static partial Regex ContinuationStart { get; }

    [GeneratedRegex(@"<!--|-->|<\?|\?>|<!|<\/[^\s>]+\s*>|<[A-Za-z_][^\s>/]*|\/>|>|""|'", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    public static partial Regex TagToken { get; }

    [GeneratedRegex(@"^\/?>", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    public static partial Regex TagEnd { get; }

    [GeneratedRegex("[A-Za-z_][A-Za-z0-9_]*", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    public static partial Regex Word { get; }
}
