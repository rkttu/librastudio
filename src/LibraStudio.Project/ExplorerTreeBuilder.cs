// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

namespace LibraStudio.Project;

/// <summary>
/// Builds a Solution Explorer tree (<see cref="ExplorerNode"/> hierarchy) from a
/// <see cref="SolutionModel"/>: solution → projects → nested folders → files.
/// </summary>
public static class ExplorerTreeBuilder
{
    /// <summary>
    /// Builds the root nodes shown in the Solution Explorer for the given solution.
    /// Returns a single solution root whose children are the projects.
    /// </summary>
    public static IReadOnlyList<ExplorerNode> Build(SolutionModel solution)
    {
        var projectNodes = new List<ExplorerNode>(solution.Projects.Count);
        foreach (var project in solution.Projects)
            projectNodes.Add(BuildProjectNode(project));

        var solutionLabel = solution.IsSingleProject
            ? $"Project '{solution.Name}'"
            : $"Solution '{solution.Name}' ({solution.Projects.Count} project{(solution.Projects.Count == 1 ? "" : "s")})";

        var solutionNode = new ExplorerNode
        {
            Text = solutionLabel,
            Kind = ExplorerNodeKind.Solution,
            Path = solution.FilePath,
        };
        solutionNode.Children.AddRange(projectNodes);

        return [solutionNode];
    }

    private static ExplorerNode BuildProjectNode(ProjectModel project)
    {
        var frameworkSuffix = string.IsNullOrEmpty(project.TargetFramework)
            ? string.Empty
            : $", {project.TargetFramework}";

        var projectNode = new ExplorerNode
        {
            Text = $"{project.Name} ({project.KindLabel}{frameworkSuffix})",
            Kind = ExplorerNodeKind.Project,
            Path = project.FilePath,
        };

        BuildFileTree(project, projectNode);
        return projectNode;
    }

    /// <summary>
    /// Populates <paramref name="projectNode"/> with a folder/file hierarchy derived
    /// from the project's source files, relative to the project directory.
    /// </summary>
    private static void BuildFileTree(ProjectModel project, ExplorerNode projectNode)
    {
        // Map of directory-relative-path → folder node, so folders are created once.
        var folderCache = new Dictionary<string, ExplorerNode>(StringComparer.OrdinalIgnoreCase);

        foreach (var file in project.SourceFiles)
        {
            var relative = Path.GetRelativePath(project.DirectoryPath, file);
            var parts = relative.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            var parent = projectNode;
            var accumulated = string.Empty;

            // All but the last segment are folders.
            for (var i = 0; i < parts.Length - 1; i++)
            {
                accumulated = accumulated.Length == 0 ? parts[i] : $"{accumulated}/{parts[i]}";
                if (!folderCache.TryGetValue(accumulated, out var folderNode))
                {
                    folderNode = new ExplorerNode
                    {
                        Text = parts[i],
                        Kind = ExplorerNodeKind.Folder,
                        Path = Path.Combine(project.DirectoryPath, accumulated.Replace('/', Path.DirectorySeparatorChar)),
                    };
                    parent.Children.Add(folderNode);
                    folderCache[accumulated] = folderNode;
                }

                parent = folderNode;
            }

            parent.Children.Add(new ExplorerNode
            {
                Text = parts[^1],
                Kind = ExplorerNodeKind.File,
                Path = file,
            });
        }

        SortChildren(projectNode);
    }

    /// <summary>Recursively sorts children: folders first, then files, each alphabetically.</summary>
    private static void SortChildren(ExplorerNode node)
    {
        node.Children.Sort(static (a, b) =>
        {
            var aFolder = a.Kind == ExplorerNodeKind.Folder;
            var bFolder = b.Kind == ExplorerNodeKind.Folder;
            if (aFolder != bFolder)
                return aFolder ? -1 : 1;
            return string.Compare(a.Text, b.Text, StringComparison.OrdinalIgnoreCase);
        });

        foreach (var child in node.Children)
            SortChildren(child);
    }
}
