namespace RS.IntegratedResumeEnvironment.Domain.Profiles;

/// <summary>
/// Contact details of the profile owner.
/// </summary>
public sealed record Contact(
    string? Email,
    string? Phone,
    string? PhoneType,
    Uri? WebsiteUrl,
    string? WebsiteType,
    string? Address,
    string? WorkAuthorization,
    int? BirthdayDay,
    int? BirthdayMonth,
    int? BirthdayYear);
