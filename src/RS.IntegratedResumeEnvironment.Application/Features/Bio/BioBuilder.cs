using System.Globalization;
using RS.IntegratedResumeEnvironment.Domain.Profiles;

namespace RS.IntegratedResumeEnvironment.Application.Features.Bio;

internal sealed class BioBuilder(Profile profile, BioLabels labels, BioKind kind, bool forDialog = false)
{
    private const int _shortExperiences = 2;
    private const int _shortHighlights = 3;

    private bool IsFull => kind is BioKind.Full;

    private bool SkillsFollowSummary => forDialog && !IsFull;

    public BioDocument Build()
    {
        List<BioSection> sections = [];
        BioSection skills = SkillSection();
        AddIf(sections, IsFull, PersonalInformationSection());
        sections.Add(AboutSection());
        AddIf(sections, SkillsFollowSummary, skills);
        sections.Add(ExperienceSection());
        sections.Add(EducationSection());
        AddIf(sections, IsFull, CertificationSection());
        sections.Add(ProjectSection());
        AddIf(sections, !SkillsFollowSummary, skills);
        AddIf(sections, IsFull, PublicationSection());
        AddIf(sections, IsFull, CourseSection());
        AddIf(sections, IsFull, HonorSection());
        AddIf(sections, IsFull, LanguageSection());
        AddIf(sections, IsFull, OrganizationSection());
        AddIf(sections, IsFull, InterestSection());
        AddIf(sections, IsFull, RecommendationSection());
        string subtitle = string.Join(" | ", new[] { profile.Headline, profile.Location }.Where(static part => !string.IsNullOrWhiteSpace(part)));
        return new BioDocument(profile.FullName, subtitle, [.. sections.Where(static section => section.Lines.Count > 0)]);
    }

    private static void AddIf(List<BioSection> sections, bool condition, BioSection section)
    {
        if (!condition)
        {
            return;
        }

        sections.Add(section);
    }

    private static List<string> Trimmed(List<string> lines)
    {
        if (lines is [.., ""])
        {
            lines.RemoveAt(lines.Count - 1);
        }

        return lines;
    }

    private static List<string> Wrapped(string? text)
    {
        return string.IsNullOrWhiteSpace(text) ? [] : [.. text.Split('\n').Select(static line => line.TrimEnd())];
    }

    private string Month(string? date)
    {
        string month = string.IsNullOrEmpty(date) ? string.Empty : date[..Math.Min(7, date.Length)];
        return forDialog ? month.Replace('-', '/') : month;
    }

    private BioSection PersonalInformationSection()
    {
        Contact contact = profile.Contact;
        (string Label, string? Value)[] fields =
        [
            (labels.Location, profile.Location),
            (labels.WorkAuthorization, contact.WorkAuthorization),
            (labels.Email, contact.Email),
            (labels.Phone, contact.Phone),
            (labels.LinkedIn, profile.SourceUrl?.ToString()),
            (labels.GitHub, contact.WebsiteUrl?.ToString()),
        ];
        return new BioSection(labels.PersonalInformation, [.. fields.Where(static field => !string.IsNullOrWhiteSpace(field.Value)).Select(static field => $"{field.Label}: {field.Value}")]);
    }

    private BioSection AboutSection()
    {
        IEnumerable<AboutEntry> entries = IsFull ? profile.About : profile.About.Take(1);
        return new BioSection(SkillsFollowSummary ? labels.Summary : labels.About, [.. entries.SelectMany(static entry => Wrapped(entry.Body))]);
    }

    private BioSection ExperienceSection()
    {
        IEnumerable<Experience> items = profile.Experiences.OrderByDescending(static item => item.StartDate, StringComparer.Ordinal);
        List<string> lines = [];
        foreach (Experience item in IsFull ? items : items.Take(_shortExperiences))
        {
            string end = string.IsNullOrEmpty(item.EndDate) ? labels.Present : Month(item.EndDate);
            lines.Add($"{item.Title}, {item.CompanyName} ({Month(item.StartDate)} - {end})");
            lines.AddRange((IsFull ? item.Highlights : item.Highlights.Take(_shortHighlights)).Select(static highlight => $"  - {highlight}"));
            if (forDialog && IsFull && item.Technologies is { Count: > 0 })
            {
                lines.Add($"  {labels.ToolsUsed}: {string.Join(", ", item.Technologies)}");
            }

            lines.Add(string.Empty);
        }

        return new BioSection(labels.Experience, Trimmed(lines), Titled: true);
    }

    private BioSection EducationSection()
    {
        IEnumerable<Education> items = profile.Educations.OrderByDescending(static item => item.EndYear);
        return EntrySection(labels.Education, titled: true, (IsFull ? items : items.Take(1)).Select(static item =>
            $"{item.Degree}, {item.FieldOfStudy} - {item.SchoolName} ({item.StartYear?.ToString(CultureInfo.InvariantCulture)}-{item.EndYear?.ToString(CultureInfo.InvariantCulture)})"));
    }

    private BioSection CertificationSection()
    {
        return EntrySection(labels.Certifications, profile.Certifications.Select(item => $"{item.Name} - {item.IssuerName} ({Month(item.IssuedOn)})"));
    }

    private BioSection ProjectSection()
    {
        IEnumerable<ProfileProject> items = profile.Projects.OrderByDescending(static item => item.StartDate, StringComparer.Ordinal);
        List<string> lines = [];
        foreach (ProfileProject item in IsFull ? items : items.Take(1))
        {
            lines.Add($"{item.Name} ({item.Role})");
            lines.AddRange(Wrapped(item.Description).Select(static line => $"  {line}"));
            lines.Add(string.Empty);
        }

        return new BioSection(labels.Projects, Trimmed(lines), Titled: true);
    }

    private BioSection SkillSection()
    {
        IEnumerable<ProfileSkill> skills = IsFull ? profile.Skills : profile.Skills.Where(static skill => skill.Core);
        return new BioSection(labels.Skills, [string.Join(", ", skills.Select(static skill => skill.Name))]);
    }

    private BioSection PublicationSection()
    {
        return EntrySection(labels.Publications, profile.Publications.Select(static item => $"{item.Title} - {item.Venue}"));
    }

    private BioSection HonorSection()
    {
        return EntrySection(labels.Honors, profile.HonorAwards.Select(static item => $"{item.Title} - {item.IssuerName}"));
    }

    private BioSection CourseSection()
    {
        return new BioSection(labels.Courses, [.. profile.Courses.Select(static item => item.Name)]);
    }

    private BioSection LanguageSection()
    {
        return new BioSection(labels.Languages, [.. profile.Languages.Select(static item => $"{item.Name} ({item.Proficiency})")]);
    }

    private BioSection OrganizationSection()
    {
        return EntrySection(labels.Organizations, profile.Organizations.Select(static item => $"{item.Name} - {item.Role}"));
    }

    private BioSection InterestSection()
    {
        return EntrySection(labels.Interests, profile.Interests);
    }

    private BioSection RecommendationSection()
    {
        return EntrySection(labels.Recommendations, profile.Recommendations.Select(static item => $"{item.CounterpartName} ({item.Direction}): {item.Body.ReplaceLineEndings(" ")}"));
    }

    private BioSection EntrySection(string heading, IEnumerable<string> entries)
    {
        return EntrySection(heading, titled: false, entries);
    }

    private BioSection EntrySection(string heading, bool titled, IEnumerable<string> entries)
    {
        List<string> lines = [];
        foreach (string entry in entries)
        {
            if (forDialog && lines.Count > 0)
            {
                lines.Add(string.Empty);
            }

            lines.Add(entry);
        }

        return new BioSection(heading, lines, titled);
    }
}
