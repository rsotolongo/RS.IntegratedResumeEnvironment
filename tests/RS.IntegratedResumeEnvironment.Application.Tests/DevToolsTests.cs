using FluentAssertions;
using RS.IntegratedResumeEnvironment.Application.Ui.Screens;
using RS.IntegratedResumeEnvironment.Domain.Tools;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Application.Tests;

/// <summary>
/// Tests of the developer tools selection and text.
/// </summary>
public sealed class DevToolsTests
{
    private static readonly SkillCatalog Catalog = new(
        ["Languages", "Data"],
        [new SkillEntry("C#", "Languages"), new SkillEntry("Go", "Languages"), new SkillEntry("SQL", "Data")]);

    /// <summary>
    /// A category limits the available skills.
    /// </summary>
    [Fact]
    public void AvailableNamesWithCategoryReturnsOnlyThatCategory()
    {
        SkillSelection selection = new(Catalog) { Category = "Data" };

        selection.AvailableNames().Should().Equal("SQL");
    }

    /// <summary>
    /// Adding moves a skill from the available to the chosen list.
    /// </summary>
    [Fact]
    public void AddMovesSkillToChosen()
    {
        SkillSelection selection = new(Catalog);

        selection.Add("Go");

        selection.ChosenNames().Should().Equal("Go");
        selection.AvailableNames().Should().Equal("C#", "SQL");
    }

    /// <summary>
    /// Adding an unknown skill changes nothing.
    /// </summary>
    [Fact]
    public void AddUnknownSkillIsIgnored()
    {
        SkillSelection selection = new(Catalog);

        selection.Add("Cobol");

        selection.ChosenNames().Should().BeEmpty();
    }

    /// <summary>
    /// Add all takes only the skills of the current category.
    /// </summary>
    [Fact]
    public void AddAllTakesCurrentCategoryOnly()
    {
        SkillSelection selection = new(Catalog) { Category = "Languages" };

        selection.AddAll();

        selection.ChosenNames().Should().Equal("C#", "Go");
    }

    /// <summary>
    /// Removing and clearing return skills to the available list.
    /// </summary>
    [Fact]
    public void RemoveAndClearReturnSkillsToAvailable()
    {
        SkillSelection selection = new(Catalog);
        selection.AddAll();

        selection.Remove("SQL");
        selection.ChosenNames().Should().Equal("C#", "Go");
        selection.Clear();

        selection.AvailableNames().Should().HaveCount(3);
    }

    /// <summary>
    /// A match lists the company, score and highlights.
    /// </summary>
    [Fact]
    public void FormatMatchListsCompanyScoreAndHighlights()
    {
        string text = DevToolsText.FormatMatch(new ExperienceMatch("Acme", 0.5, ["One", "Two"]));

        text.Should().Be("Company: Acme\n\nRetrieval similarity: 0.5000\n\nHighlights:\n\n- One\n- Two");
    }

    /// <summary>
    /// No match reports the closest similarity.
    /// </summary>
    [Fact]
    public void FormatMatchWithoutCompanyReportsNoMatch()
    {
        string text = DevToolsText.FormatMatch(new ExperienceMatch(CompanyName: null, 0.25, []));

        text.Should().Be("No experience matched this description.\n\nClosest retrieval similarity: 0.2500");
    }
}
