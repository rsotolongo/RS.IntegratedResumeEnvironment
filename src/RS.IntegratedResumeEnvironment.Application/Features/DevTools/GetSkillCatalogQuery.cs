using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Tools;

namespace RS.IntegratedResumeEnvironment.Application.Features.DevTools;

internal sealed record GetSkillCatalogQuery : IQuery<Result<SkillCatalog, Error>>;
