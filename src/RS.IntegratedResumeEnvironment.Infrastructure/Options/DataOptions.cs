using System.ComponentModel.DataAnnotations;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Options;

/// <summary>
/// Location of the local fallback files.
/// </summary>
public sealed class DataOptions
{
    /// <summary>
    /// The configuration section name.
    /// </summary>
    public const string SectionName = "Data";

    /// <summary>
    /// Gets the directory of the JSON files, absolute or relative to the application directory.
    /// </summary>
    [Required]
    public string Directory { get; init; } = "data";
}
