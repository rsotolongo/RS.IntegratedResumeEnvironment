namespace RS.IntegratedResumeEnvironment.Application.Features.Bio;

internal sealed record BioSection(string Heading, IReadOnlyList<string> Lines, bool Titled = false);
