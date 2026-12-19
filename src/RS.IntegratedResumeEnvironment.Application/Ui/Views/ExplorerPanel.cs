using RS.IntegratedResumeEnvironment.Application.Ui.Styling;
using RS.IntegratedResumeEnvironment.Domain.Content;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Views;

internal sealed class ExplorerPanel : BorlandFrame
{
    public ExplorerPanel()
        : base(BorlandSchemes.Frame, BorlandSchemes.Desktop)
    {
        SetCaption("Explorer");
        Body.Add(Tree);
        FocusTarget = Tree;
        AttachScroll(Tree);
        Tree.SelectionChanged += OnSelectionChanged;
    }

    public event EventHandler<FileSelectedEventArgs>? FileSelected;

    private ScrollTreeView Tree { get; } = new() { X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill() };

    public void Load(FolderNode root)
    {
        ArgumentNullException.ThrowIfNull(root);
        Tree.ClearObjects();
        TreeNode node = Build(root);
        Tree.AddObject(node);
        Tree.Expand(node);
        Tree.SetNeedsDraw();
    }

    public void Clear()
    {
        Tree.ClearObjects();
        Tree.SetNeedsDraw();
    }

    private static TreeNode Build(FolderNode folder)
    {
        TreeNode node = new() { Text = folder.Name, Tag = folder };
        foreach (FolderNode child in folder.Folders.OrderBy(static item => item.Name, StringComparer.OrdinalIgnoreCase))
        {
            node.Children.Add(Build(child));
        }

        foreach (FileNode file in folder.Files.OrderBy(static item => item.Name, StringComparer.OrdinalIgnoreCase))
        {
            node.Children.Add(new TreeNode { Text = file.Name, Tag = file });
        }

        return node;
    }

    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs<ITreeNode> args)
    {
        if (args.NewValue?.Tag is not FileNode file)
        {
            return;
        }

        FileSelected?.Invoke(this, new FileSelectedEventArgs(file));
    }
}
