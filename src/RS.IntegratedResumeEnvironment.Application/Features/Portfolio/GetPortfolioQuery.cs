using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Repositories;
using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Application.Features.Portfolio;

internal sealed record GetPortfolioQuery : IQuery<Result<Sourced<IReadOnlyList<RepositoryLink>>, Error>>;
