using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Application.Features.Export;
using RS.IntegratedResumeEnvironment.Application.Features.Portfolio;
using RS.IntegratedResumeEnvironment.Application.Ui.Dialogs;
using RS.IntegratedResumeEnvironment.Application.Ui.Screens;
using RS.IntegratedResumeEnvironment.Application.Ui.Styling;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Repositories;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Domain.Terminal;
using Terminal.Gui.App;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Presenters;

internal sealed class ResultScreenPresenter(IApplication app, ISender sender, BackgroundWork work, string downloadsDirectory)
{
    private const int _bioWidth = 90;

    public Locale Locale { get; set; } = Locale.En;

    public bool Dark { get; set; } = true;

    public void Show(ApplicationScript script)
    {
        work.Start(ct => LoadAsync(script, ct));
    }

    private static List<StyledLine> ErrorLines(Error error)
    {
        return [StyledLine.Of(error.Description, SpanStyle.Red)];
    }

    private async Task LoadAsync(ApplicationScript script, CancellationToken ct)
    {
        Task shown = script.Application switch
        {
            "BusinessCard" => ShowBusinessCardAsync(script.DownloadFormats, ct),
            "ShortBio" => ShowBioAsync(BioKind.Short, "Short Bio", script.DownloadFormats, ct),
            "FullBio" => ShowBioAsync(BioKind.Full, "Full Bio", script.DownloadFormats, ct),
            "PortfolioLanding" => ShowPortfolioAsync(ct),
            "DevTools" => ShowDevToolsAsync(ct),
            _ => OnUiAsync(() => DialogFactory.ShowMessage(app, script.Application, "This tool is not available in the console yet."), ct),
        };
        await shown.ConfigureAwait(false);
    }

    private async Task ShowBusinessCardAsync(IReadOnlyList<string> formats, CancellationToken ct)
    {
        Result<Sourced<BusinessCard>, Error> card = await sender.SendAsync(new GetBusinessCardQuery(Locale), ct).ConfigureAwait(false);
        IEnumerable<DialogAction> downloads = card.IsSuccess
            ? formats.Where(static format => format is "jpg" or "png" or "vcf")
                .Select(format => DownloadAction(format, token => SaveCardAsync(card.Value.Value, format, token)))
            : [];
        await PresentAsync("Business Card", card.IsSuccess ? BusinessCardScreen.Render(card.Value.Value) : ErrorLines(card.Error), [.. downloads], ct).ConfigureAwait(false);
    }

    private async Task ShowBioAsync(BioKind kind, string title, IReadOnlyList<string> formats, CancellationToken ct)
    {
        Locale locale = Locale;
        Result<Sourced<BioDocument>, Error> bio = await sender.SendAsync(new GetBioQuery(locale, kind), ct).ConfigureAwait(false);
        List<DialogAction> downloads = [];
        if (bio.IsSuccess)
        {
            foreach (string name in formats)
            {
                ExportFormat? format = name switch
                {
                    "json" => ExportFormat.Json,
                    "md" => ExportFormat.Markdown,
                    "xml" => ExportFormat.Xml,
                    "pdf" => ExportFormat.Pdf,
                    "docx" => ExportFormat.Docx,
                    _ => null,
                };
                if (format is { } selected)
                {
                    downloads.Add(DownloadAction(name, token => sender.SendAsync(new ExportBioCommand(locale, kind, selected, downloadsDirectory), token)));
                }
            }
        }

        await PresentAsync(title, bio.IsSuccess ? BioScreen.Render(bio.Value.Value, _bioWidth) : ErrorLines(bio.Error), downloads, ct).ConfigureAwait(false);
    }

    private async Task ShowPortfolioAsync(CancellationToken ct)
    {
        Result<Sourced<IReadOnlyList<RepositoryLink>>, Error> repositories = await sender.SendAsync(new GetPortfolioQuery(), ct).ConfigureAwait(false);
        await PresentAsync("Portfolio Landing", repositories.IsSuccess ? PortfolioScreen.Render(repositories.Value.Value) : ErrorLines(repositories.Error), [], ct).ConfigureAwait(false);
    }

    private Task ShowDevToolsAsync(CancellationToken ct)
    {
        string scheme = Dark ? BorlandSchemes.Desktop : BorlandSchemes.LightDesktop;
        return OnUiAsync(() => work.Start(token => ShowDevToolsDialogAsync(scheme, token)), ct);
    }

    private async Task ShowDevToolsDialogAsync(string scheme, CancellationToken ct)
    {
        using DevToolsDialog dialog = new(app, sender, work, scheme);
        await dialog.ShowAsync(ct).ConfigureAwait(false);
    }

    private Task OnUiAsync(Action action, CancellationToken ct)
    {
        return app.InvokeAsync(action, ct);
    }

    private Task PresentAsync(string title, IReadOnlyList<StyledLine> lines, IReadOnlyList<DialogAction> actions, CancellationToken ct)
    {
        string scheme = Dark ? BorlandSchemes.Desktop : BorlandSchemes.LightDesktop;
        return OnUiAsync(() => work.Start(token => DialogFactory.ShowTextAsync(app, title, lines, scheme, actions, token)), ct);
    }

    private DialogAction DownloadAction(string format, Func<CancellationToken, Task<Result<string, Error>>> save)
    {
        return new DialogAction("_" + format.ToUpperInvariant(), () => work.Start(ct => ExportAsync(save, ct)));
    }

    private Task<Result<string, Error>> SaveCardAsync(BusinessCard card, string format, CancellationToken ct)
    {
        return DownloadFile.SaveAsync(downloadsDirectory, $"Ricardo-Sotolongo-business-card.{format}", () => BusinessCardWriter.Write(card, format), ct);
    }

    private async Task ExportAsync(Func<CancellationToken, Task<Result<string, Error>>> save, CancellationToken ct)
    {
        Result<string, Error> result = await Task.Run(() => save(ct), ct).ConfigureAwait(false);
        string message = result.IsSuccess ? $"Saved to {result.Value}" : result.Error.Description;
        await OnUiAsync(() => DialogFactory.ShowMessage(app, "Download", message), ct).ConfigureAwait(false);
    }
}
