// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

namespace LibraStudio.Project;

/// <summary>
/// An in-memory model of a solution (parsed from a <c>.slnx</c> file) or a
/// synthetic single-project "solution" created when a lone <c>.csproj</c> is opened.
/// </summary>
public sealed class SolutionModel
{
    /// <summary>Solution name (file name without extension).</summary>
    public required string Name { get; init; }

    /// <summary>
    /// Absolute path to the backing <c>.slnx</c> file, or the <c>.csproj</c> path
    /// when a single project was opened directly.
    /// </summary>
    public required string FilePath { get; init; }

    /// <summary>Absolute path to the directory that contains the solution.</summary>
    public required string DirectoryPath { get; init; }

    /// <summary>Whether this model was synthesized from a single opened project.</summary>
    public bool IsSingleProject { get; init; }

    /// <summary>The projects contained in the solution.</summary>
    public IReadOnlyList<ProjectModel> Projects { get; init; } = [];
}
