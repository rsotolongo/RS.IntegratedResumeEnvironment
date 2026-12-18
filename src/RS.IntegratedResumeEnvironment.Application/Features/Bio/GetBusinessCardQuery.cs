using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Application.Features.Bio;

internal sealed record GetBusinessCardQuery(Locale Locale) : IQuery<Result<Sourced<BusinessCard>, Error>>;
