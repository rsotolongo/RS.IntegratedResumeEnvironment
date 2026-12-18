namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// The complete professional profile.
/// </summary>
public sealed record Profile(
    string Slug,
    string Locale,
    string FullName,
    string? Headline,
    Uri? SourceUrl,
    string? Location,
    int Connections,
    int Followers,
    string? OpenToWorkVisibility,
    IReadOnlyList<string> OpenToWorkRoles,
    string? ExtractedAt,
    Contact Contact,
    IReadOnlyList<AboutEntry> About,
    IReadOnlyList<Experience> Experiences,
    IReadOnlyList<Education> Educations,
    IReadOnlyList<Certification> Certifications,
    IReadOnlyList<ProfileProject> Projects,
    IReadOnlyList<ProfileSkill> Skills,
    IReadOnlyList<SkillCategory> SkillCategories,
    IReadOnlyList<CategoryGroup> CategoryGroups,
    IReadOnlyList<Publication> Publications,
    IReadOnlyList<Course> Courses,
    IReadOnlyList<HonorAward> HonorAwards,
    IReadOnlyList<LanguageSkill> Languages,
    IReadOnlyList<Organization> Organizations,
    IReadOnlyList<string> Interests,
    IReadOnlyList<Recommendation> Recommendations);
