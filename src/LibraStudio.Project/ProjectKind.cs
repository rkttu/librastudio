// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

namespace LibraStudio.Project;

/// <summary>
/// The high-level kind of a .NET project, inferred from its output type.
/// </summary>
public enum ProjectKind
{
    /// <summary>Unrecognized or unsupported project type.</summary>
    Unknown = 0,

    /// <summary>An executable application (OutputType Exe / WinExe).</summary>
    Console,

    /// <summary>A class library (OutputType Library or unspecified).</summary>
    ClassLibrary,
}
