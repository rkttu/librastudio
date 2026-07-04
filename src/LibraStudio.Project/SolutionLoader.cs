// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

using System.Xml.Linq;

namespace LibraStudio.Project;

/// <summary>
/// Loads a solution model from a <c>.slnx</c> file or a single <c>.csproj</c> file.
/// </summary>
public static class SolutionLoader
{
    /// <summary>
    /// Loads a solution or project. Dispatches on the file extension:
    /// <c>.slnx</c> → full solution; <c>.csproj</c> → single-project solution.
    /// Returns null when the path is unsupported or unreadable.
    /// </summary>
    public static SolutionModel? Load(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return null;

        var extension = Path.GetExtension(path).ToLowerInvariant();
        return extension switch
        {
            ".slnx" => LoadSolution(path),
            ".csproj" => LoadProjectAsSolution(path),
            _ => null,
        };
    }

    /// <summary>The open-file dialog filter for solutions and projects.</summary>
    public static string OpenFilter =>
        "Solutions & Projects|*.slnx;*.csproj|Solution Files|*.slnx|Project Files|*.csproj|All Files|*.*";

    /// <summary>
    /// Parses a <c>.slnx</c> solution file, loading each referenced project.
    /// </summary>
    public static SolutionModel? LoadSolution(string slnxPath)
    {
        try
        {
            var fullPath = Path.GetFullPath(slnxPath);
            if (!File.Exists(fullPath))
                return null;

            var directory = Path.GetDirectoryName(fullPath) ?? Directory.GetCurrentDirectory();
            var doc = XDocument.Load(fullPath);

            var projects = new List<ProjectModel>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var projectElement in doc.Descendants()
                         .Where(e => string.Equals(e.Name.LocalName, "Project", StringComparison.OrdinalIgnoreCase)))
            {
                var relativePath = (string?)projectElement.Attribute("Path")
                    ?? (string?)projectElement.Attribute("path");
                if (string.IsNullOrWhiteSpace(relativePath))
                    continue;

                var resolved = Path.GetFullPath(Path.Combine(directory, relativePath.Replace('\\', Path.DirectorySeparatorChar)));
                if (!seen.Add(resolved))
                    continue;

                var project = ProjectLoader.Load(resolved);
                if (project is not null)
                    projects.Add(project);
            }

            return new SolutionModel
            {
                Name = Path.GetFileNameWithoutExtension(fullPath),
                FilePath = fullPath,
                DirectoryPath = directory,
                IsSingleProject = false,
                Projects = projects,
            };
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Loads a single <c>.csproj</c> and wraps it in a synthetic one-project solution.
    /// </summary>
    public static SolutionModel? LoadProjectAsSolution(string csprojPath)
    {
        var project = ProjectLoader.Load(csprojPath);
        if (project is null)
            return null;

        return new SolutionModel
        {
            Name = project.Name,
            FilePath = project.FilePath,
            DirectoryPath = project.DirectoryPath,
            IsSingleProject = true,
            Projects = [project],
        };
    }
}
