namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// A published paper or article.
/// </summary>
public sealed record Publication(
    string Title,
    string? Venue,
    string? Description,
    string? PublishedOn,
    Uri? Url,
    string? Doi);
