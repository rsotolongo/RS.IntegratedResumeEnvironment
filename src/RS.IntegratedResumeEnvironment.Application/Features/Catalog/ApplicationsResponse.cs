using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Application.Features.Catalog;

internal sealed record ApplicationsResponse(IReadOnlyList<OpenableApplication> Applications, DataOrigin Origin);
