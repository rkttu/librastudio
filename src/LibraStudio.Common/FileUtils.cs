// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

namespace LibraStudio.Common;

/// <summary>
/// Utility methods for file operations.
/// </summary>
public static class FileUtils
{
    /// <summary>
    /// Gets a display name for a file path (just the file name).
    /// </summary>
    public static string GetDisplayName(string? filePath)
    {
        if (string.IsNullOrEmpty(filePath))
            return "Untitled";

        return Path.GetFileName(filePath);
    }

    /// <summary>
    /// Gets the file extension filter string for the open/save dialog.
    /// </summary>
    public static string GetAllFilesFilter()
        => "All Files|*.*|C# Files|*.cs|JSON Files|*.json|XML Files|*.xml|Text Files|*.txt|Markdown Files|*.md";

    /// <summary>
    /// Reads file content safely, returning null on failure.
    /// </summary>
    public static string? ReadFileContent(string filePath)
    {
        try
        {
            return File.ReadAllText(filePath);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Writes content to file safely, returning success status.
    /// </summary>
    public static bool WriteFileContent(string filePath, string content)
    {
        try
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(filePath, content);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
