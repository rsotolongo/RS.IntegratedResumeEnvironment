using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Features.Catalog;
using RS.IntegratedResumeEnvironment.Application.Features.Content;
using RS.IntegratedResumeEnvironment.Application.Rendering;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Content;
using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Components.State;

internal sealed class WorkspaceState(ISender sender, TerminalState terminal)
{
    private int _fileRequest;

    public event EventHandler? Changed;

    public IReadOnlyList<OpenableApplication> Applications { get; private set; } = [];

    public OpenableApplication? OpenApplication { get; private set; }

    public DataOrigin? Origin { get; private set; }

    public WorkspaceTab Tab { get; private set; }

    public string? FileName { get; private set; }

    public IReadOnlyList<StyledLine> FileLines { get; private set; } = [];

    public string? Error { get; private set; }

    public ISet<FolderNode> ExpandedFolders { get; } = new HashSet<FolderNode>(ReferenceEqualityComparer.Instance);

    public Locale Locale { get; private set; } = Locale.En;

    public bool Dark { get; private set; } = true;

    public async Task LoadAsync(CancellationToken ct)
    {
        Result<ApplicationsResponse, Error> result = await sender.SendAsync(new GetApplicationsQuery(), ct).ConfigureAwait(true);
        if (result.IsSuccess)
        {
            Applications = result.Value.Applications;
            Origin = result.Value.Origin;
        }
        else
        {
            Error = result.Error.Description;
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Open(OpenableApplication application)
    {
        OpenApplication = application;
        terminal.Reset(application.Script.Name);
        Reset();
    }

    public void Close()
    {
        OpenApplication = null;
        terminal.Reset(applicationName: null);
        Reset();
    }

    public async Task OpenFileAsync(FileNode file, CancellationToken ct)
    {
        int request = ++_fileRequest;
        GetFileTextQuery query = new(file.Name, file.Lines, Invert: !Dark);
        Result<FileText, Error> text = await sender.SendAsync(query, ct).ConfigureAwait(true);

        // A slow image must not replace a file selected after it.
        if (request != _fileRequest)
        {
            return;
        }

        Show(file.Name, text);
    }

    public void Select(WorkspaceTab tab)
    {
        Tab = tab;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void SetLocale(Locale locale)
    {
        Locale = locale;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void SetDark(bool dark)
    {
        Dark = dark;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void DismissError()
    {
        Error = null;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void Show(string fileName, Result<FileText, Error> text)
    {
        FileName = fileName;
        FileLines = text.IsSuccess
            ? [.. text.Value.Lines.Select(line => SyntaxHighlighter.Highlight(line, text.Value.Language))]
            : [StyledLine.Of(text.Error.Description, SpanStyle.Red)];
        Select(WorkspaceTab.Editor);
    }

    private void Reset()
    {
        _fileRequest++;
        FileName = null;
        FileLines = [];
        ExpandedFolders.Clear();
        Select(WorkspaceTab.Files);
    }
}
