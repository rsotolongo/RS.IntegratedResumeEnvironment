using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Tools;

namespace RS.IntegratedResumeEnvironment.Application.Features.DevTools;

internal sealed class SummarizeSkillsQueryHandler(ISkillSummarizer summarizer) : IQueryHandler<SummarizeSkillsQuery, Result<string, Error>>
{
    public Task<Result<string, Error>> HandleAsync(SummarizeSkillsQuery query, CancellationToken ct)
    {
        return summarizer.SummarizeAsync(query.Skills, ct);
    }
}
