using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Tools;

namespace RS.IntegratedResumeEnvironment.Application.Features.DevTools;

internal sealed record CompareExperienceQuery(string JobDescription) : IQuery<Result<ExperienceMatch, Error>>;
