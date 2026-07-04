// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

using System.Xml.Linq;

namespace LibraStudio.Project;

/// <summary>
/// Parses a <c>.csproj</c> file into a <see cref="ProjectModel"/>.
/// Supports SDK-style projects; infers <see cref="ProjectKind"/> from
/// <c>OutputType</c> and enumerates <c>.cs</c> source files.
/// </summary>
public static class ProjectLoader
{
    private static readonly string[] ExcludedDirectoryNames = ["bin", "obj", ".vs", ".git", "node_modules"];

    /// <summary>
    /// Loads and parses a project file. Returns null if the file is missing or unreadable.
    /// </summary>
    public static ProjectModel? Load(string csprojPath)
    {
        try
        {
            var fullPath = Path.GetFullPath(csprojPath);
            if (!File.Exists(fullPath))
                return null;

            var directory = Path.GetDirectoryName(fullPath) ?? Directory.GetCurrentDirectory();
            var doc = XDocument.Load(fullPath);

            var outputType = FindPropertyValue(doc, "OutputType");
            var targetFramework =
                FindPropertyValue(doc, "TargetFramework")
                ?? FindPropertyValue(doc, "TargetFrameworks");

            return new ProjectModel
            {
                Name = Path.GetFileNameWithoutExtension(fullPath),
                FilePath = fullPath,
                DirectoryPath = directory,
                Kind = InferKind(outputType),
                TargetFramework = targetFramework,
                SourceFiles = EnumerateSourceFiles(directory),
            };
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Maps an <c>OutputType</c> value to a <see cref="ProjectKind"/>.
    /// <c>Exe</c>/<c>WinExe</c> are treated as console/app; anything else
    /// (including a missing value, the SDK default) is a class library.
    /// </summary>
    private static ProjectKind InferKind(string? outputType)
    {
        if (string.IsNullOrWhiteSpace(outputType))
            return ProjectKind.ClassLibrary;

        return outputType.Trim().ToLowerInvariant() switch
        {
            "exe" or "winexe" or "appcontainerexe" => ProjectKind.Console,
            "library" or "module" => ProjectKind.ClassLibrary,
            _ => ProjectKind.Unknown,
        };
    }

    /// <summary>
    /// Finds the last value of an MSBuild property element by local name
    /// (namespace- and case-insensitive; "last wins" like MSBuild evaluation).
    /// </summary>
    private static string? FindPropertyValue(XDocument doc, string propertyName)
    {
        string? value = null;
        foreach (var element in doc.Descendants())
        {
            if (string.Equals(element.Name.LocalName, propertyName, StringComparison.OrdinalIgnoreCase))
                value = element.Value;
        }

        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    /// <summary>
    /// Recursively enumerates <c>.cs</c> files under the project directory,
    /// skipping build output and tooling directories.
    /// </summary>
    private static IReadOnlyList<string> EnumerateSourceFiles(string directory)
    {
        var results = new List<string>();
        CollectSourceFiles(directory, results);
        results.Sort(StringComparer.OrdinalIgnoreCase);
        return results;
    }

    private static void CollectSourceFiles(string directory, List<string> results)
    {
        IEnumerable<string> files;
        try
        {
            files = Directory.EnumerateFiles(directory, "*.cs");
        }
        catch
        {
            return;
        }

        foreach (var file in files)
            results.Add(file);

        IEnumerable<string> subDirectories;
        try
        {
            subDirectories = Directory.EnumerateDirectories(directory);
        }
        catch
        {
            return;
        }

        foreach (var subDirectory in subDirectories)
        {
            var name = Path.GetFileName(subDirectory);
            if (IsExcludedDirectory(name))
                continue;

            CollectSourceFiles(subDirectory, results);
        }
    }

    private static bool IsExcludedDirectory(string name)
    {
        foreach (var excluded in ExcludedDirectoryNames)
        {
            if (string.Equals(name, excluded, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return name.StartsWith('.');
    }
}
