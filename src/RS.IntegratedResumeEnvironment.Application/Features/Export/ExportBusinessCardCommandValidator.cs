using FluentValidation;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal sealed class ExportBusinessCardCommandValidator : AbstractValidator<ExportBusinessCardCommand>
{
    public ExportBusinessCardCommandValidator()
    {
        RuleFor(static command => command.Directory).NotEmpty().WithErrorCode("Export.DirectoryRequired");
        RuleFor(static command => command.Format).Must(static format => format is "jpg" or "png" or "vcf").WithErrorCode("Export.FormatUnknown");
    }
}
