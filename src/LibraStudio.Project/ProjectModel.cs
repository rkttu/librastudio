// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

namespace LibraStudio.Project;

/// <summary>
/// An in-memory model of a single .NET project parsed from a <c>.csproj</c> file.
/// </summary>
public sealed class ProjectModel
{
    /// <summary>Project name (file name without extension).</summary>
    public required string Name { get; init; }

    /// <summary>Absolute path to the <c>.csproj</c> file.</summary>
    public required string FilePath { get; init; }

    /// <summary>Absolute path to the directory that contains the project.</summary>
    public required string DirectoryPath { get; init; }

    /// <summary>The inferred project kind (console app / class library).</summary>
    public ProjectKind Kind { get; init; } = ProjectKind.Unknown;

    /// <summary>The target framework moniker(s), e.g. <c>net10.0</c>, or null when absent.</summary>
    public string? TargetFramework { get; init; }

    /// <summary>Source files (<c>.cs</c>) discovered under the project directory, as absolute paths.</summary>
    public IReadOnlyList<string> SourceFiles { get; init; } = [];

    /// <summary>A short, human-readable description of the project kind + TFM.</summary>
    public string KindLabel => Kind switch
    {
        ProjectKind.Console => "Console",
        ProjectKind.ClassLibrary => "Class Library",
        _ => "Project",
    };
}
