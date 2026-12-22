using System.Collections.ObjectModel;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Features.DevTools;
using RS.IntegratedResumeEnvironment.Application.Rendering;
using RS.IntegratedResumeEnvironment.Console.Ui.Styling;
using RS.IntegratedResumeEnvironment.Console.Ui.Views;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Tools;
using Terminal.Gui.App;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Console.Ui.Dialogs;

internal sealed class DevToolsDialog(IApplication app, ISender sender, BackgroundWork work, string scheme) : IDisposable
{
    private const string _allCategories = "All categories";
    private const int _wrapWidth = 64;
    private const int _listBottom = 12;
    private const int _tabWidth = 24;

    private readonly BorlandDialog _dialog = new("Tools", Dim.Percent(90), Dim.Percent(90));
    private readonly List<View> _skillViews = [];
    private readonly List<View> _compareViews = [];
    private readonly List<string> _categoryNames = [];
    private readonly ListView _categories = NewList();
    private readonly ListView _available = NewList();
    private readonly ListView _chosen = NewList();
    private readonly Label _status = new() { X = 1, Y = Pos.AnchorEnd(4), Width = Dim.Fill(1) };
    private readonly ScrollTextView _summary = new() { X = 1, Y = Pos.AnchorEnd(10), Width = Dim.Fill(1), Height = 5 };
    private readonly ScrollTextView _match = new() { X = 1, Y = 9, Width = Dim.Fill(1), Height = Dim.Fill(5) };
    private readonly TextField _job = new() { X = 1, Y = 3, Width = Dim.Fill(1), SchemeName = BorlandSchemes.Console };
    private SkillSelection? _selection;
    private bool _skillsTab = true;
    private bool _busy;

    public async Task ShowAsync(CancellationToken ct)
    {
        Build();
        work.Start(LoadCatalogAsync);
        await app.RunAsync(_dialog, ct).ConfigureAwait(false);
    }

    public void Dispose()
    {
        _categories.Dispose();
        _available.Dispose();
        _chosen.Dispose();
        _status.Dispose();
        _summary.Dispose();
        _match.Dispose();
        _job.Dispose();
        _dialog.Dispose();
    }

    private static ListView NewList()
    {
        return new ListView { SchemeName = BorlandSchemes.List, CanFocus = true };
    }

    private static Label NewLabel(string text, Pos x, Pos y)
    {
        return new Label { Text = text, X = x, Y = y };
    }

    private static Button NewButton(string label, Action run, bool isDefault)
    {
        Button button = new() { Text = label, IsDefault = isDefault, NoDecorations = true, NoPadding = true, SchemeName = BorlandSchemes.Button, ShadowStyle = ShadowStyles.Opaque };
        button.Accepting += (_, args) =>
        {
            run();
            args.Handled = true;
        };
        return button;
    }

    private static void Show(View view, bool visible)
    {
        view.Visible = visible;
        view.CanFocus = visible && (view is ListView or TextField or ScrollTextView);
    }

    private static void AddAll(View body, IEnumerable<View> views)
    {
        foreach (View view in views)
        {
            body.Add(view);
        }
    }

    private static IReadOnlyList<StyledLine> Lines(string text)
    {
        return [.. TextWrap.Wrap(text, _wrapWidth).Select(static line => StyledLine.Plain(line))];
    }

    private void Build()
    {
        View body = _dialog.Panel.Body;
        Button skills = NewButton("Skill _Summarize", () => SelectTab(skills: true), isDefault: false);
        Button compare = NewButton("E_xperience Compare", () => SelectTab(skills: false), isDefault: false);
        skills.X = 1;
        skills.Width = _tabWidth;
        compare.X = _tabWidth + 3;
        compare.Width = _tabWidth;
        AddAll(body, [skills, compare]);
        BuildSkills(body);
        BuildCompare(body);
        body.Add(_status);
        _dialog.AddButton(NewButton("_Run", RunCurrent, isDefault: true), isDefault: true);
        _dialog.AddButton(NewButton("C_lear", ClearCurrent, isDefault: false), isDefault: false);
        _dialog.AddButton(NewButton("_Close", _dialog.RequestStop, isDefault: false), isDefault: false);
        SelectTab(skills: true);
    }

    private void BuildSkills(View body)
    {
        _categories.X = 1;
        _available.X = Pos.Right(_categories) + 1;
        _chosen.X = Pos.Right(_available) + 1;
        _categories.Width = Dim.Percent(28);
        _available.Width = Dim.Percent(32);
        _chosen.Width = Dim.Fill(1);
        foreach (ListView list in new[] { _categories, _available, _chosen })
        {
            list.Y = 3;
            list.Height = Dim.Fill(_listBottom);
        }

        _summary.SchemeName = scheme;
        _categories.ValueChanged += (_, args) => OnCategoryChanged(args.NewValue);
        _available.Accepted += (_, _) => Move(_available, add: true);
        _chosen.Accepted += (_, _) => Move(_chosen, add: false);
        View[] views =
        [
            NewLabel("Categories:", 1, 2),
            NewLabel("Skills (Enter adds):", Pos.Left(_available), 2),
            NewLabel("Selected (Enter removes):", Pos.Left(_chosen), 2),
            NewLabel("Summary:", 1, Pos.AnchorEnd(11)),
            _categories,
            _available,
            _chosen,
            _summary,
        ];
        _skillViews.AddRange(views);
        AddAll(body, views);
    }

    private void BuildCompare(View body)
    {
        _match.SchemeName = scheme;
        View[] views = [NewLabel("Job Description (one line):", 1, 2), _job, NewLabel("Best Match:", 1, 8), _match];
        _compareViews.AddRange(views);
        AddAll(body, views);
    }

    private void SelectTab(bool skills)
    {
        _skillsTab = skills;
        foreach (View view in _skillViews)
        {
            Show(view, skills);
        }

        foreach (View view in _compareViews)
        {
            Show(view, !skills);
        }

        View first = skills ? _categories : _job;
        first.SetFocus();
        SetStatus(string.Empty);
    }

    private void SetStatus(string text)
    {
        _status.Text = text;
        _status.SetNeedsDraw();
    }

    private void OnCategoryChanged(int? index)
    {
        if (_selection is null || index is not { } selected || selected >= _categoryNames.Count)
        {
            return;
        }

        _selection.Category = selected is 0 ? string.Empty : _categoryNames[selected];
        work.Start(_ => RefreshSkillsAsync());
    }

    private void Move(ListView from, bool add)
    {
        List<string> source = add ? _selection?.AvailableNames() ?? [] : _selection?.ChosenNames() ?? [];
        if (_selection is null || from.SelectedItem is not { } index || index >= source.Count)
        {
            return;
        }

        if (add)
        {
            _selection.Add(source[index]);
        }
        else
        {
            _selection.Remove(source[index]);
        }

        work.Start(_ => RefreshSkillsAsync());
    }

    private async Task RefreshSkillsAsync()
    {
        if (_selection is null)
        {
            return;
        }

        await _available.SetSourceAsync(new ObservableCollection<string>(_selection.AvailableNames())).ConfigureAwait(true);
        await _chosen.SetSourceAsync(new ObservableCollection<string>(_selection.ChosenNames())).ConfigureAwait(true);
    }

    private void ClearCurrent()
    {
        if (_skillsTab)
        {
            _selection?.Clear();
            _summary.Lines = [];
            work.Start(_ => RefreshSkillsAsync());
            return;
        }

        _job.Text = string.Empty;
        _match.Lines = [];
    }

    private void RunCurrent()
    {
        if (_busy)
        {
            return;
        }

        if (_skillsTab)
        {
            RunSummarize();
            return;
        }

        RunCompare();
    }

    private void RunSummarize()
    {
        List<string> skills = _selection?.ChosenNames() ?? [];
        if (skills.Count is 0)
        {
            SetStatus("Select at least one skill.");
            return;
        }

        Begin("Summarizing...");
        work.Start(ct => SummarizeAsync(skills, ct));
    }

    private void RunCompare()
    {
        string text = _job.Text;
        if (string.IsNullOrWhiteSpace(text))
        {
            SetStatus("Enter a job description.");
            return;
        }

        Begin("Comparing...");
        work.Start(ct => CompareAsync(text, ct));
    }

    private void Begin(string status)
    {
        _busy = true;
        SetStatus(status);
    }

    private async Task LoadCatalogAsync(CancellationToken ct)
    {
        await app.InvokeAsync(() => SetStatus("Loading categories and skills..."), ct).ConfigureAwait(false);
        Result<SkillCatalog, Error> catalog = await sender.SendAsync(new GetSkillCatalogQuery(), ct).ConfigureAwait(false);
        await app.InvokeAsync(() => work.Start(_ => ShowCatalogAsync(catalog)), ct).ConfigureAwait(false);
    }

    private async Task ShowCatalogAsync(Result<SkillCatalog, Error> catalog)
    {
        if (!catalog.IsSuccess)
        {
            SetStatus(catalog.Error.Description);
            return;
        }

        _selection = new SkillSelection(catalog.Value);
        _categoryNames.Clear();
        _categoryNames.Add(_allCategories);
        _categoryNames.AddRange(catalog.Value.Categories);
        await _categories.SetSourceAsync(new ObservableCollection<string>(_categoryNames)).ConfigureAwait(true);
        await RefreshSkillsAsync().ConfigureAwait(true);
        SetStatus($"Loaded {catalog.Value.Categories.Count} categories and {catalog.Value.Skills.Count} skills.");
    }

    private async Task SummarizeAsync(IReadOnlyList<string> skills, CancellationToken ct)
    {
        Result<string, Error> summary = await sender.SendAsync(new SummarizeSkillsQuery(skills), ct).ConfigureAwait(false);
        string shown = summary.IsSuccess ? summary.Value : DevToolsText.Unavailable(summary.Error.Description, DevToolsText.ExampleSummary);
        await app.InvokeAsync(() => Finish(_summary, shown, summary.IsSuccess, "Summary ready."), ct).ConfigureAwait(false);
    }

    private async Task CompareAsync(string text, CancellationToken ct)
    {
        Result<ExperienceMatch, Error> match = await sender.SendAsync(new CompareExperienceQuery(text), ct).ConfigureAwait(false);
        string shown = match.IsSuccess ? DevToolsText.FormatMatch(match.Value) : DevToolsText.Unavailable(match.Error.Description, DevToolsText.ExampleComparison);
        await app.InvokeAsync(() => Finish(_match, shown, match.IsSuccess, "Comparison ready."), ct).ConfigureAwait(false);
    }

    private void Finish(ScrollTextView target, string text, bool succeeded, string done)
    {
        target.Lines = Lines(text);
        _busy = false;
        SetStatus(succeeded ? done : "The service is unavailable.");
    }
}
