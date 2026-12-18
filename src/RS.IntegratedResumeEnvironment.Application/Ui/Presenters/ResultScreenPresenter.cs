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
using Terminal.Gui.App;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Presenters;

internal sealed class ResultScreenPresenter(IApplication app, ISender sender, BackgroundWork work)
{
    private const int _bioWidth = 90;

    public Locale Locale { get; set; } = Locale.En;

    public bool Dark { get; set; } = true;

    public void Show(string application)
    {
        work.Start(ct => LoadAsync(application, ct));
    }

    private static List<StyledLine> ErrorLines(Error error)
    {
        return [StyledLine.Of(error.Description, SpanStyle.Red)];
    }

    private async Task LoadAsync(string application, CancellationToken ct)
    {
        Task shown = application switch
        {
            "BusinessCard" => ShowBusinessCardAsync(ct),
            "ShortBio" => ShowBioAsync(BioKind.Short, "Short Bio", ct),
            "FullBio" => ShowBioAsync(BioKind.Full, "Full Bio", ct),
            "PortfolioLanding" => ShowPortfolioAsync(ct),
            _ => OnUiAsync(() => DialogFactory.ShowMessage(app, application, "This tool is not available in the console yet."), ct),
        };
        await shown.ConfigureAwait(false);
    }

    private async Task ShowBusinessCardAsync(CancellationToken ct)
    {
        Result<Sourced<BusinessCard>, Error> card = await sender.SendAsync(new GetBusinessCardQuery(Locale), ct).ConfigureAwait(false);
        await PresentAsync("Business Card", card.IsSuccess ? BusinessCardScreen.Render(card.Value.Value) : ErrorLines(card.Error), [], ct).ConfigureAwait(false);
    }

    private async Task ShowBioAsync(BioKind kind, string title, CancellationToken ct)
    {
        Locale locale = Locale;
        Result<Sourced<BioDocument>, Error> bio = await sender.SendAsync(new GetBioQuery(locale, kind), ct).ConfigureAwait(false);
        DialogAction[] downloads =
        [
            new DialogAction("_JSON", () => Export(locale, kind, ExportFormat.Json)),
            new DialogAction("_Markdown", () => Export(locale, kind, ExportFormat.Markdown)),
            new DialogAction("_XML", () => Export(locale, kind, ExportFormat.Xml)),
        ];
        await PresentAsync(title, bio.IsSuccess ? BioScreen.Render(bio.Value.Value, _bioWidth) : ErrorLines(bio.Error), bio.IsSuccess ? downloads : [], ct).ConfigureAwait(false);
    }

    private async Task ShowPortfolioAsync(CancellationToken ct)
    {
        Result<Sourced<IReadOnlyList<RepositoryLink>>, Error> repositories = await sender.SendAsync(new GetPortfolioQuery(), ct).ConfigureAwait(false);
        await PresentAsync("Portfolio Landing", repositories.IsSuccess ? PortfolioScreen.Render(repositories.Value.Value) : ErrorLines(repositories.Error), [], ct).ConfigureAwait(false);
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

    private void Export(Locale locale, BioKind kind, ExportFormat format)
    {
        string directory = Directory.GetCurrentDirectory();
        work.Start(ct => ExportAsync(new ExportBioCommand(locale, kind, format, directory), ct));
    }

    private async Task ExportAsync(ExportBioCommand command, CancellationToken ct)
    {
        Result<string, Error> result = await sender.SendAsync(command, ct).ConfigureAwait(false);
        string message = result.IsSuccess ? $"Saved to {result.Value}" : result.Error.Description;
        await OnUiAsync(() => DialogFactory.ShowMessage(app, "Download", message), ct).ConfigureAwait(false);
    }
}
