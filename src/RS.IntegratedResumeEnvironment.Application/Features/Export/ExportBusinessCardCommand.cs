using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal sealed record ExportBusinessCardCommand(BusinessCard Card, string Format, string Directory) : ICommand<Result<string, Error>>;
