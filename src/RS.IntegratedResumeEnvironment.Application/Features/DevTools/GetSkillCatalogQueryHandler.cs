using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Tools;

namespace RS.IntegratedResumeEnvironment.Application.Features.DevTools;

internal sealed class GetSkillCatalogQueryHandler(ISkillCatalogSource catalog) : IQueryHandler<GetSkillCatalogQuery, Result<SkillCatalog, Error>>
{
    public Task<Result<SkillCatalog, Error>> HandleAsync(GetSkillCatalogQuery query, CancellationToken ct)
    {
        return catalog.GetAsync(ct);
    }
}
