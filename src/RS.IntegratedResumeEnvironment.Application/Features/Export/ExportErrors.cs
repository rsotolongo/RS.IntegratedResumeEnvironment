using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal static class ExportErrors
{
    public static Error WriteFailed(string path)
    {
        return new Error("Export.WriteFailed", $"The file '{path}' could not be written.", ErrorType.Failure);
    }
}
