namespace RS.IntegratedResumeEnvironment.Application.Features.Bio;

internal sealed record BioDocument(string Title, string Subtitle, IReadOnlyList<BioSection> Sections);
