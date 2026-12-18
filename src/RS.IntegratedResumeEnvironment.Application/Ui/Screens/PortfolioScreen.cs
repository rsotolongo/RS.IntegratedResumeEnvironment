using RS.IntegratedResumeEnvironment.Application.Ui.Styling;
using RS.IntegratedResumeEnvironment.Domain.Repositories;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Screens;

internal static class PortfolioScreen
{
    public static List<StyledLine> Render(IReadOnlyList<RepositoryLink> repositories)
    {
        ArgumentNullException.ThrowIfNull(repositories);
        List<StyledLine> lines = [StyledLine.Of("Portfolio", SpanStyle.Heading), StyledLine.Plain(string.Empty)];
        foreach (RepositoryLink repository in repositories)
        {
            lines.Add(StyledLine.Of("■ " + repository.Name, SpanStyle.Cyan));
            lines.Add(StyledLine.Plain("    " + repository.Url));
            lines.Add(StyledLine.Plain(string.Empty));
        }

        return lines;
    }
}
