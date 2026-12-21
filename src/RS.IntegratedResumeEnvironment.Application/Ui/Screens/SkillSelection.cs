using RS.IntegratedResumeEnvironment.Domain.Tools;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Screens;

internal sealed class SkillSelection(SkillCatalog catalog)
{
    private readonly List<string> _chosen = [];

    public string Category { get; set; } = string.Empty;

    public List<string> AvailableNames()
    {
        return [.. catalog.Skills.Where(IsAvailable).Select(static skill => skill.Name)];
    }

    public List<string> ChosenNames()
    {
        return [.. _chosen];
    }

    public void Add(string name)
    {
        if (!AvailableNames().Contains(name, StringComparer.Ordinal))
        {
            return;
        }

        _chosen.Add(name);
    }

    public void AddAll()
    {
        _chosen.AddRange(AvailableNames());
    }

    public void Remove(string name)
    {
        _ = _chosen.Remove(name);
    }

    public void Clear()
    {
        _chosen.Clear();
    }

    private bool IsAvailable(SkillEntry skill)
    {
        bool inCategory = Category.Length is 0 || string.Equals(skill.Category, Category, StringComparison.Ordinal);
        return inCategory && !_chosen.Contains(skill.Name, StringComparer.Ordinal);
    }
}
