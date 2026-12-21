using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Application.Features.DevTools;

internal sealed record SummarizeSkillsQuery(IReadOnlyList<string> Skills) : IQuery<Result<string, Error>>;
