using FluentValidation;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal sealed class ExportBioCommandValidator : AbstractValidator<ExportBioCommand>
{
    public ExportBioCommandValidator()
    {
        RuleFor(static command => command.Directory).NotEmpty().WithErrorCode("Export.DirectoryRequired");
        RuleFor(static command => command.Format).IsInEnum().WithErrorCode("Export.FormatUnknown");
        RuleFor(static command => command.Kind).IsInEnum().WithErrorCode("Export.KindUnknown");
    }
}
