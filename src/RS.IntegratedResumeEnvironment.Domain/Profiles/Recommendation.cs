namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// A recommendation given or received.
/// </summary>
public sealed record Recommendation(
    string Direction,
    string CounterpartName,
    string? CounterpartHeadline,
    string? Relationship,
    string Body,
    string? RecommendedOn);
