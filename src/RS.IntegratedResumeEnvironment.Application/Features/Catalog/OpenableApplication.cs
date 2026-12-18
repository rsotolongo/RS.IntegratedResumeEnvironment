using RS.IntegratedResumeEnvironment.Domain.Content;
using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Application.Features.Catalog;

internal sealed record OpenableApplication(ApplicationEntry Entry, ApplicationScript Script);
