using System.Text;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Profiles;
using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal sealed class ExportBioCommandHandler(IProfileSource profiles) : ICommandHandler<ExportBioCommand, Result<string, Error>>
{
    public async Task<Result<string, Error>> HandleAsync(ExportBioCommand command, CancellationToken ct)
    {
        Result<Sourced<Profile>, Error> profile = await profiles.GetAsync(command.Locale, ct).ConfigureAwait(false);
        if (!profile.IsSuccess)
        {
            return profile.Error;
        }

        BioDocument document = new BioBuilder(profile.Value.Value, BioLabels.For(command.Locale), command.Kind).Build();
        return await DownloadFile.SaveAsync(command.Directory, FileNameOf(command), () => Render(command.Format, document), ct).ConfigureAwait(false);
    }

    private static string FileNameOf(ExportBioCommand command)
    {
        string kind = command.Kind is BioKind.Full ? "full" : "short";
        string locale = command.Locale is Locale.Es ? "es" : "en";
        string extension = command.Format switch
        {
            ExportFormat.Json => "json",
            ExportFormat.Markdown => "md",
            ExportFormat.Xml => "xml",
            ExportFormat.Pdf => "pdf",
            ExportFormat.Docx => "docx",
            _ => throw new ArgumentOutOfRangeException(nameof(command)),
        };
        return $"Ricardo-Sotolongo-{kind}-bio-{locale}.{extension}";
    }

    private static byte[] Render(ExportFormat format, BioDocument document)
    {
        return format switch
        {
            ExportFormat.Json => Encoding.UTF8.GetBytes(BioJsonWriter.Write(document)),
            ExportFormat.Markdown => Encoding.UTF8.GetBytes(BioMarkdownWriter.Write(document)),
            ExportFormat.Xml => Encoding.UTF8.GetBytes(BioXmlWriter.Write(document)),
            ExportFormat.Pdf => BioPdfWriter.Write(document),
            ExportFormat.Docx => BioDocxWriter.Write(document),
            _ => throw new ArgumentOutOfRangeException(nameof(format)),
        };
    }
}
