// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

using Aprillz.MewUI;
using Aprillz.MewUI.Controls;
using LibraStudio.Project;

namespace LibraStudio.Shell;

/// <summary>
/// The Solution Explorer tool window: a <see cref="TreeView"/> over the loaded
/// solution's projects, folders, and source files. Selecting a file raises
/// <see cref="FileActivated"/> so the shell can open it in the editor.
/// </summary>
public sealed class SolutionExplorerView
{
    private readonly TreeView _treeView;
    private readonly Border _root;

    public SolutionExplorerView()
    {
        _treeView = new TreeView()
            .ItemHeight(22)
            .Indent(16);

        _treeView.SelectedNodeChanged += OnSelectedNodeChanged;

        _root = new Border()
            .WithTheme((t, b) => b.Background(t.Palette.ContainerBackground))
            .Child(_treeView);

        ControlExtensions.ItemsSource(_treeView, new List<TreeViewNode>());
    }

    /// <summary>The UI element to host inside the layout.</summary>
    public UIElement Root => _root;

    /// <summary>Raised with the absolute file path when a file node is selected.</summary>
    public event Action<string>? FileActivated;

    /// <summary>Rebuilds the tree for the given solution and expands the top levels.</summary>
    public void Load(SolutionModel solution)
    {
        var roots = ExplorerTreeBuilder.Build(solution);

        var nodes = new List<TreeViewNode>(roots.Count);
        var toExpand = new List<TreeViewNode>();
        foreach (var root in roots)
            nodes.Add(ToTreeNode(root, 0, toExpand));

        ControlExtensions.ItemsSource(_treeView, nodes);

        // Expand the solution and project nodes by default (VS-like).
        foreach (var node in toExpand)
            _treeView.Expand(node);
    }

    /// <summary>Clears the tree (no solution loaded).</summary>
    public void Clear() => ControlExtensions.ItemsSource(_treeView, new List<TreeViewNode>());

    /// <summary>
    /// Recursively converts an <see cref="ExplorerNode"/> into a <see cref="TreeViewNode"/>,
    /// collecting the solution- and project-level nodes (depth ≤ 1) for auto-expansion.
    /// </summary>
    private static TreeViewNode ToTreeNode(ExplorerNode node, int depth, List<TreeViewNode> toExpand)
    {
        var children = new List<TreeViewNode>(node.Children.Count);
        foreach (var child in node.Children)
            children.Add(ToTreeNode(child, depth + 1, toExpand));

        // Carry the source node as the tag so selection can recover the file path.
        var treeNode = new TreeViewNode(node.Text, children, node);

        if (node.IsExpandable && depth <= 1)
            toExpand.Add(treeNode);

        return treeNode;
    }

    private void OnSelectedNodeChanged(TreeViewNode? node)
    {
        if (node?.Tag is ExplorerNode { IsFile: true, Path: { } path })
            FileActivated?.Invoke(path);
    }
}
