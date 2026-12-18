using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Application.Features.Catalog;

internal sealed record GetApplicationsQuery : IQuery<Result<ApplicationsResponse, Error>>;
