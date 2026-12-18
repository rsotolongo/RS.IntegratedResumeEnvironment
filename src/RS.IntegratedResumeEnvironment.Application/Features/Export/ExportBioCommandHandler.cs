using System.Text;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Profiles;
using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal sealed class ExportBioCommandHandler(IProfileSource profiles) : ICommandHandler<ExportBioCommand, Result<string, Error>>
{
    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);

    public async Task<Result<string, Error>> HandleAsync(ExportBioCommand command, CancellationToken ct)
    {
        Result<Sourced<Profile>, Error> profile = await profiles.GetAsync(command.Locale, ct).ConfigureAwait(false);
        if (!profile.IsSuccess)
        {
            return profile.Error;
        }

        BioDocument document = new BioBuilder(profile.Value.Value, BioLabels.For(command.Locale), command.Kind).Build();
        string path = Path.Combine(command.Directory, FileNameOf(command));
        try
        {
            Directory.CreateDirectory(command.Directory);
            await File.WriteAllTextAsync(path, Render(command.Format, document), Utf8, ct).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return ExportErrors.WriteFailed(path);
        }

        return path;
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
            _ => "json",
        };
        return $"bio-{kind}-{locale}.{extension}";
    }

    private static string Render(ExportFormat format, BioDocument document)
    {
        return format switch
        {
            ExportFormat.Json => BioJsonWriter.Write(document),
            ExportFormat.Markdown => BioMarkdownWriter.Write(document),
            ExportFormat.Xml => BioXmlWriter.Write(document),
            _ => BioJsonWriter.Write(document),
        };
    }
}
