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

    /// <summary>
    /// Gets the base address of the content API.
    /// </summary>
    [Required]
    public Uri ContentBaseAddress { get; init; } = new("https://localhost/");

    /// <summary>
    /// Gets the base address of the profile API.
    /// </summary>
    [Required]
    public Uri ProfileBaseAddress { get; init; } = new("https://localhost/");

    /// <summary>
    /// Gets the base address of the repositories API.
    /// </summary>
    [Required]
    public Uri RepositoriesBaseAddress { get; init; } = new("https://localhost/");

    /// <summary>
    /// Gets the slug of the profile owner.
    /// </summary>
    [Required]
    public string ProfileSlug { get; init; } = string.Empty;
}
