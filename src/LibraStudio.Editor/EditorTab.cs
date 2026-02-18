// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

using Aprillz.MewUI;

namespace LibraStudio.Editor;

/// <summary>
/// Represents the state of a single editor tab (one open file or untitled buffer).
/// </summary>
public sealed class EditorTab
{
    private static int _untitledCounter;
    private int _untitledIndex;

    /// <summary>
    /// The file path on disk, or null if this is an untitled buffer.
    /// </summary>
    public string? FilePath { get; set; }

    /// <summary>
    /// Display name for the tab header.
    /// </summary>
    public string DisplayName => GetDisplayName();

    /// <summary>
    /// The observable text content bound to the MultiLineTextBox.
    /// </summary>
    public ObservableValue<string> Content { get; } = new(string.Empty);

    /// <summary>
    /// Whether the buffer has unsaved changes.
    /// </summary>
    public ObservableValue<bool> IsDirty { get; } = new(false);

    /// <summary>
    /// The original content loaded from disk (used to detect dirty state).
    /// </summary>
    public string OriginalContent { get; set; } = string.Empty;

    /// <summary>
    /// Creates a new untitled editor tab.
    /// </summary>
    public static EditorTab CreateUntitled()
    {
        var untitledIndex = Interlocked.Increment(ref _untitledCounter);
        return new EditorTab
        {
            FilePath = null,
            _untitledIndex = untitledIndex,
        };
    }

    /// <summary>
    /// Creates an editor tab for an existing file.
    /// </summary>
    public static EditorTab CreateFromFile(string filePath, string content)
    {
        var tab = new EditorTab
        {
            FilePath = filePath,
            OriginalContent = content,
        };
        tab.Content.Value = content;
        return tab;
    }

    /// <summary>
    /// Marks the tab as saved with the given path and current content.
    /// </summary>
    public void MarkSaved(string filePath)
    {
        FilePath = filePath;
        OriginalContent = Content.Value;
        IsDirty.Value = false;
    }

    /// <summary>
    /// Recalculates dirty state by comparing current content to original.
    /// </summary>
    public void UpdateDirtyState()
    {
        IsDirty.Value = !string.Equals(Content.Value, OriginalContent, StringComparison.Ordinal);
    }

    private string GetDisplayName()
    {
        var name = string.IsNullOrEmpty(FilePath)
            ? $"Untitled-{_untitledIndex}"
            : Path.GetFileName(FilePath);

        return IsDirty.Value ? $"{name} •" : name;
    }
}
