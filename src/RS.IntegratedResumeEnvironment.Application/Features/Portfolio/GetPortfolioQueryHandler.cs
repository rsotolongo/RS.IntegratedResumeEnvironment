using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Repositories;
using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Application.Features.Portfolio;

internal sealed class GetPortfolioQueryHandler(IRepositorySource repositories)
    : IQueryHandler<GetPortfolioQuery, Result<Sourced<IReadOnlyList<RepositoryLink>>, Error>>
{
    public Task<Result<Sourced<IReadOnlyList<RepositoryLink>>, Error>> HandleAsync(GetPortfolioQuery query, CancellationToken ct)
    {
        return repositories.GetAsync(ct);
    }
}
