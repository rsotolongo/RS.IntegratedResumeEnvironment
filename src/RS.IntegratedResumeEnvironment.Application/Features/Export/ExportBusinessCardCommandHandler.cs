using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal sealed class ExportBusinessCardCommandHandler : ICommandHandler<ExportBusinessCardCommand, Result<string, Error>>
{
    public Task<Result<string, Error>> HandleAsync(ExportBusinessCardCommand command, CancellationToken ct)
    {
        string fileName = $"Ricardo-Sotolongo-business-card.{command.Format}";
        return DownloadFile.SaveAsync(command.Directory, fileName, () => BusinessCardWriter.Write(command.Card, command.Format), ct);
    }
}
