// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

namespace LibraStudio.Project;

/// <summary>The kind of a node shown in the Solution Explorer tree.</summary>
public enum ExplorerNodeKind
{
    Solution,
    Project,
    Folder,
    File,
}

/// <summary>
/// A UI-agnostic node in the Solution Explorer tree. A tree of these is produced
/// by <see cref="ExplorerTreeBuilder"/> and bound to the UI's tree view.
/// </summary>
public sealed class ExplorerNode
{
    /// <summary>Display text for the node.</summary>
    public required string Text { get; init; }

    /// <summary>The node kind (solution / project / folder / file).</summary>
    public required ExplorerNodeKind Kind { get; init; }

    /// <summary>
    /// The associated file-system path: the file for <see cref="ExplorerNodeKind.File"/>,
    /// the <c>.csproj</c>/<c>.slnx</c> for project/solution nodes, or the directory for folders.
    /// </summary>
    public string? Path { get; init; }

    /// <summary>Child nodes.</summary>
    public List<ExplorerNode> Children { get; } = [];

    /// <summary>Whether this node represents an openable file.</summary>
    public bool IsFile => Kind == ExplorerNodeKind.File;

    /// <summary>Whether this node can be expanded (everything except files).</summary>
    public bool IsExpandable => Kind != ExplorerNodeKind.File;

    /// <summary>A stable key used by the tree for selection/expansion persistence.</summary>
    public string Key => Path is null ? $"{Kind}:{Text}" : $"{Kind}:{Path}";
}
