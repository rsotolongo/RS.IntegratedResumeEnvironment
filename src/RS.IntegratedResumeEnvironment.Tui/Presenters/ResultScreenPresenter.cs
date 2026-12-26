using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Application.Features.Export;
using RS.IntegratedResumeEnvironment.Application.Features.Portfolio;
using RS.IntegratedResumeEnvironment.Application.Rendering;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Repositories;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Domain.Terminal;
using RS.IntegratedResumeEnvironment.Tui.Dialogs;
using RS.IntegratedResumeEnvironment.Tui.Styling;
using Terminal.Gui.App;

namespace RS.IntegratedResumeEnvironment.Tui.Presenters;

internal sealed class ResultScreenPresenter(IApplication app, ISender sender, BackgroundWork work, string downloadsDirectory, Func<string, string?> exported)
{
    private const int _bioWidth = 90;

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
            "ShortBio" => ShowBioAsync(BioKind.Short, "Short Bio", script, ct),
            "FullBio" => ShowBioAsync(BioKind.Full, "Full Bio", script, ct),
            "PortfolioLanding" => ShowPortfolioAsync(ct),
            "DevTools" => ShowDevToolsAsync(ct),
            _ => OnUiAsync(() => DialogFactory.ShowMessage(app, script.Application, "This tool is not available in the console yet."), ct),
        };
        await shown.ConfigureAwait(false);
    }

    private async Task ShowBusinessCardAsync(IReadOnlyList<string> formats, CancellationToken ct)
    {
        Result<Sourced<BusinessCard>, Error> card = await sender.SendAsync(new GetBusinessCardQuery(Locale.En), ct).ConfigureAwait(false);
        IEnumerable<DialogAction> downloads = card.IsSuccess
            ? formats.Where(static format => format is "jpg" or "png" or "vcf")
                .Select(format => DownloadAction(format, token => sender.SendAsync(new ExportBusinessCardCommand(card.Value.Value, format, downloadsDirectory), token)))
            : [];
        await PresentAsync("Business Card", card.IsSuccess ? BusinessCardScreen.Render(card.Value.Value) : ErrorLines(card.Error), [.. downloads], ct).ConfigureAwait(false);
    }

    private async Task ShowBioAsync(BioKind kind, string title, ApplicationScript script, CancellationToken ct)
    {
        Locale locale = script.Locales is [var first, ..] ? first : Locale.En;
        Locale? selected;
        do
        {
            Locale displayed = locale;
            selected = null;
            Result<Sourced<BioDocument>, Error> bio = await sender.SendAsync(new GetBioQuery(displayed, kind), ct).ConfigureAwait(false);
            List<DialogAction> actions = bio.IsSuccess ? BioDownloads(script.DownloadFormats, kind, displayed) : [];
            foreach (Locale option in script.Locales.Where(option => option != displayed))
            {
                actions.Add(new DialogAction(option is Locale.Es ? "_Spanish" : "_English", () => selected = option, CloseAfter: true));
            }

            List<StyledLine> lines = bio.IsSuccess ? BioScreen.Render(bio.Value.Value, _bioWidth) : ErrorLines(bio.Error);
            string scheme = Dark ? BorlandSchemes.Desktop : BorlandSchemes.LightDesktop;
            Task dialog = Task.CompletedTask;
            await OnUiAsync(() => dialog = DialogFactory.ShowTextAsync(app, title, lines, scheme, actions, ct), ct).ConfigureAwait(false);
            await dialog.ConfigureAwait(false);
            locale = selected.GetValueOrDefault();
        }
        while (selected is not null && !ct.IsCancellationRequested);
    }

    private List<DialogAction> BioDownloads(IReadOnlyList<string> formats, BioKind kind, Locale locale)
    {
        List<DialogAction> actions = [];
        foreach (string name in formats)
        {
            if (ExportFormatNames.Parse(name) is { } format)
            {
                actions.Add(DownloadAction(name, token => sender.SendAsync(new ExportBioCommand(locale, kind, format, downloadsDirectory), token)));
            }
        }

        return actions;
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

    private void Announce(Result<string, Error> result)
    {
        string? message = result.IsSuccess ? exported(result.Value) : result.Error.Description;
        if (message is null)
        {
            return;
        }

        DialogFactory.ShowMessage(app, "Download", message);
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

    private async Task ExportAsync(Func<CancellationToken, Task<Result<string, Error>>> save, CancellationToken ct)
    {
        Result<string, Error> result = await Task.Run(() => save(ct), ct).ConfigureAwait(false);
        await OnUiAsync(() => Announce(result), ct).ConfigureAwait(false);
    }
}
