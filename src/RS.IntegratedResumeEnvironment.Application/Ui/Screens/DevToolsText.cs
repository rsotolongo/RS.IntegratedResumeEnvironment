using RS.IntegratedResumeEnvironment.Domain.Tools;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Screens;

internal static class DevToolsText
{
    public const string ExampleSummary = "Example skills include C#, PostgreSQL and automated testing.\n\n"
        + "Builds data-backed applications in C#, using PostgreSQL to store and query application data. "
        + "Uses automated tests to verify business rules and check that changes preserve expected behavior.";

    public const string ExampleComparison = "Example job description asks for experience writing PostgreSQL-backed C# APIs.\n\n"
        + "The example highlights a project involving C# service endpoints and PostgreSQL queries. "
        + "The live tool reports retrieval similarity.";

    public static string FormatMatch(ExperienceMatch match)
    {
        ArgumentNullException.ThrowIfNull(match);
        string score = match.Score.ToString("F4", System.Globalization.CultureInfo.InvariantCulture);
        if (match.CompanyName is not { } company)
        {
            return $"No experience matched this description.\n\nClosest retrieval similarity: {score}";
        }

        string[] head = [$"Company: {company}", string.Empty, $"Retrieval similarity: {score}", string.Empty, "Highlights:", string.Empty];
        return string.Join('\n', head.Concat(match.Highlights.Select(static highlight => "- " + highlight)));
    }

    public static string Unavailable(string error, string example)
    {
        return $"{error}\n\nPrecomputed example:\n{example}";
    }
}
