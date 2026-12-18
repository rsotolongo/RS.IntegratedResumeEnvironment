namespace RS.IntegratedResumeEnvironment.Application.Ui.Screens;

internal static class TextWrap
{
    public static List<string> Wrap(string text, int width)
    {
        ArgumentNullException.ThrowIfNull(text);
        int limit = Math.Max(8, width);
        List<string> lines = [];
        foreach (string paragraph in text.Split('\n'))
        {
            lines.AddRange(WrapParagraph(paragraph.TrimEnd(), limit));
        }

        return lines;
    }

    private static List<string> WrapParagraph(string paragraph, int limit)
    {
        if (paragraph.Length <= limit)
        {
            return [paragraph];
        }

        string indent = new(' ', paragraph.Length - paragraph.TrimStart().Length);
        string hanging = paragraph.TrimStart().StartsWith("- ", StringComparison.Ordinal) ? indent + "  " : indent;
        List<string> lines = [];
        string current = string.Empty;
        foreach (string word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string candidate = current.Length is 0 ? indent + word : current + " " + word;
            if (candidate.Length > limit && current.Length > 0)
            {
                lines.Add(current);
                candidate = hanging + word;
            }

            current = candidate;
        }

        lines.Add(current);
        return lines;
    }
}
