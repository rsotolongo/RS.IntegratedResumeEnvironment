using System.ComponentModel.DataAnnotations;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Options;

/// <summary>
/// Addresses of the live APIs.
/// </summary>
public sealed class ApiOptions
{
    /// <summary>
    /// The configuration section name.
    /// </summary>
    public const string SectionName = "Api";

    private const string _placeholder = "https://localhost/";

    /// <summary>
    /// Gets the base address of the content API.
    /// </summary>
    [Required]
    public Uri ContentBaseAddress { get; init; } = new(_placeholder);

    /// <summary>
    /// Gets the base address of the profile API.
    /// </summary>
    [Required]
    public Uri ProfileBaseAddress { get; init; } = new(_placeholder);

    /// <summary>
    /// Gets the base address of the repositories API.
    /// </summary>
    [Required]
    public Uri RepositoriesBaseAddress { get; init; } = new(_placeholder);

    /// <summary>
    /// Gets the base address of the skills catalog service.
    /// </summary>
    [Required]
    public Uri SkillsCatalogBaseAddress { get; init; } = new(_placeholder);

    /// <summary>
    /// Gets the base address of the skills summarizer service.
    /// </summary>
    [Required]
    public Uri SkillsSummarizerBaseAddress { get; init; } = new(_placeholder);

    /// <summary>
    /// Gets the base address of the experience comparer service.
    /// </summary>
    [Required]
    public Uri ExperienceComparerBaseAddress { get; init; } = new(_placeholder);

    /// <summary>
    /// Gets the slug of the profile owner.
    /// </summary>
    [Required]
    public string ProfileSlug { get; init; } = string.Empty;
}
