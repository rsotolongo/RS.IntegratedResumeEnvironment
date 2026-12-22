using ProQualEx.TextUtils;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.FileTypes;
using RS.IntegratedResumeEnvironment.Application.Indentation;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Content;

namespace RS.IntegratedResumeEnvironment.Application.Features.Content;

internal sealed class GetFileTextQueryHandler(ITextUtils textUtils) : IQueryHandler<GetFileTextQuery, Result<FileText, Error>>
{
    public Task<Result<FileText, Error>> HandleAsync(GetFileTextQuery query, CancellationToken ct)
    {
        // Decoding a large image takes long enough to freeze the UI thread the query is sent from.
        return FileTypeTable.IsImage(query.FileName)
            ? Task.Run(() => RenderImage(query), ct)
            : Task.FromResult(ReadText(query));
    }

    private static Result<FileText, Error> ReadText(GetFileTextQuery query)
    {
        FileText text = new(Indenter.Reindent(query.FileName, query.Lines), FileTypeTable.LanguageOf(query.FileName));
        return Result<FileText, Error>.Success(text);
    }

    private Result<FileText, Error> RenderImage(GetFileTextQuery query)
    {
        string base64 = string.Concat(query.Lines);
        var result = Result<FileText, Error>.Failure(ContentErrors.ImageNotDecodable(query.FileName));
        if (!string.IsNullOrWhiteSpace(base64))
        {
            var options = new AsciiRenderOptions { Columns = Math.Clamp(query.Columns, 1, AsciiRenderOptions.MaxColumns), Invert = query.Invert };
            try
            {
                result = Result<FileText, Error>.Success(new FileText(textUtils.RenderASCII(base64, options), FileTypeTable.PlainText));
            }
            catch (Exception exception) when (exception is FormatException or InvalidDataException)
            {
                // The failure result built above already names the file.
            }
        }

        return result;
    }
}
