using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.FileTypes;
using RS.IntegratedResumeEnvironment.Application.Indentation;
using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Application.Features.Content;

internal sealed class GetFileTextQueryHandler : IQueryHandler<GetFileTextQuery, Result<FileText, Error>>
{
    public Task<Result<FileText, Error>> HandleAsync(GetFileTextQuery query, CancellationToken ct)
    {
        FileText text = new(Indenter.Reindent(query.FileName, query.Lines), FileTypeTable.LanguageOf(query.FileName));
        return Task.FromResult(Result<FileText, Error>.Success(text));
    }
}
