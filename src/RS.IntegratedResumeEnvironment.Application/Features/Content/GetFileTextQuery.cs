using ProQualEx.TextUtils;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;

namespace RS.IntegratedResumeEnvironment.Application.Features.Content;

internal sealed record GetFileTextQuery(string FileName, IReadOnlyList<string> Lines, int Columns = AsciiRenderOptions.DefaultColumns, bool Invert = false)
    : IQuery<Result<FileText, Error>>;
