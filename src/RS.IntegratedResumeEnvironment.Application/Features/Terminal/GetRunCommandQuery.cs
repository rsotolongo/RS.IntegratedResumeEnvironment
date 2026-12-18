using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Application.Features.Terminal;

internal sealed record GetRunCommandQuery(ApplicationScript Script) : IQuery<Result<CommandScript, Error>>;
