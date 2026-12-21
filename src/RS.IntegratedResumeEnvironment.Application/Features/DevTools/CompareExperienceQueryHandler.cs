using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Tools;

namespace RS.IntegratedResumeEnvironment.Application.Features.DevTools;

internal sealed class CompareExperienceQueryHandler(IExperienceComparer comparer) : IQueryHandler<CompareExperienceQuery, Result<ExperienceMatch, Error>>
{
    public Task<Result<ExperienceMatch, Error>> HandleAsync(CompareExperienceQuery query, CancellationToken ct)
    {
        return comparer.CompareAsync(query.JobDescription, ct);
    }
}
