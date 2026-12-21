using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal static class DownloadFile
{
    public static async Task<Result<string, Error>> SaveAsync(string directory, string fileName, Func<byte[]> render, CancellationToken ct)
    {
        string path = Path.Combine(directory, fileName);
        string temporary = Path.Combine(directory, Path.GetRandomFileName());
        Result<string, Error> result = path;
        try
        {
            ct.ThrowIfCancellationRequested();
            byte[] bytes = render();
            Directory.CreateDirectory(directory);
            await File.WriteAllBytesAsync(temporary, bytes, ct).ConfigureAwait(false);
            ct.ThrowIfCancellationRequested();
            File.Move(temporary, path, overwrite: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidOperationException or DllNotFoundException)
        {
            result = ExportErrors.WriteFailed(path);
        }
        finally
        {
            if (File.Exists(temporary))
            {
                File.Delete(temporary);
            }
        }

        return result;
    }
}
