using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal sealed record ExportBioCommand(Locale Locale, BioKind Kind, ExportFormat Format, string Directory) : ICommand<Result<string, Error>>;
