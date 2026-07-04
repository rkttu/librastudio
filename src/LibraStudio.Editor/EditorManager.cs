// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

using Aprillz.MewUI;
using Aprillz.MewUI.Controls;
using LibraStudio.Common;

namespace LibraStudio.Editor;

/// <summary>
/// Manages the tabbed editor area — creating tabs, tracking active tab,
/// and coordinating file I/O.
/// </summary>
public sealed class EditorManager
{
    private readonly List<EditorTab> _tabs = [];
    private readonly Dictionary<string, EditorTab> _openFileTabs = new(StringComparer.OrdinalIgnoreCase);
    private readonly TabControl _tabControl;
    private readonly ObservableValue<string> _statusText;
    private readonly ObservableValue<string> _cursorInfoText;
    private readonly Window _window;

    private EditorTab? _activeTab;

    public EditorManager(
        TabControl tabControl,
        ObservableValue<string> statusText,
        ObservableValue<string> cursorInfoText,
        Window window)
    {
        _tabControl = tabControl;
        _statusText = statusText;
        _cursorInfoText = cursorInfoText;
        _window = window;

        _tabControl.SelectionChanged += OnTabSelectionChanged;
    }

    /// <summary>
    /// The currently active editor tab.
    /// </summary>
    public EditorTab? ActiveTab => _activeTab;

    /// <summary>
    /// All open tabs.
    /// </summary>
    public IReadOnlyList<EditorTab> Tabs => _tabs;

    /// <summary>
    /// Creates a new untitled tab and switches to it.
    /// </summary>
    public void NewFile()
    {
        var tab = EditorTab.CreateUntitled();
        AddTabToControl(tab);
        _statusText.Value = "New file created";
    }

    /// <summary>
    /// Opens a file dialog and loads the selected file into a new tab.
    /// </summary>
    public void OpenFile()
    {
        var path = FileDialog.OpenFile(new OpenFileDialogOptions
        {
            Title = "Open File",
            Filter = FileUtils.GetAllFilesFilter(),
            Owner = _window.Handle,
        });

        if (string.IsNullOrEmpty(path))
            return;

        OpenFilePath(path);
    }

    /// <summary>
    /// Opens a file at the given path. If already open, switches to it.
    /// </summary>
    public void OpenFilePath(string path)
    {
        var normalizedPath = NormalizePath(path);

        if (_openFileTabs.TryGetValue(normalizedPath, out var existingTab))
        {
            var existingIndex = _tabs.IndexOf(existingTab);
            if (existingIndex >= 0)
            {
                _tabControl.SelectedIndex = existingIndex;
                return;
            }

            _openFileTabs.Remove(normalizedPath);
        }

        var content = FileUtils.ReadFileContent(normalizedPath);
        if (content is null)
        {
            _statusText.Value = $"Failed to read: {normalizedPath}";
            return;
        }

        var tab = EditorTab.CreateFromFile(normalizedPath, content);
        AddTabToControl(tab);
        _statusText.Value = $"Opened: {Path.GetFileName(normalizedPath)}";
    }

    /// <summary>
    /// Saves the active tab. If untitled, prompts for a file name.
    /// </summary>
    public void SaveFile()
    {
        if (_activeTab is null) return;

        if (string.IsNullOrEmpty(_activeTab.FilePath))
        {
            SaveFileAs();
            return;
        }

        DoSave(_activeTab, _activeTab.FilePath);
    }

    /// <summary>
    /// Prompts for a file name and saves the active tab.
    /// </summary>
    public void SaveFileAs()
    {
        if (_activeTab is null) return;

        var path = FileDialog.SaveFile(new SaveFileDialogOptions
        {
            Title = "Save File As",
            Filter = FileUtils.GetAllFilesFilter(),
            OverwritePrompt = true,
            Owner = _window.Handle,
        });

        if (string.IsNullOrEmpty(path))
            return;

        DoSave(_activeTab, path);
        RefreshTabHeader(_activeTab);
    }

    /// <summary>
    /// Closes the active tab. Prompts to save if dirty.
    /// </summary>
    public void CloseActiveTab()
    {
        if (_activeTab is null) return;

        CloseTab(_activeTab);
    }

    /// <summary>
    /// Closes all tabs except the currently active tab.
    /// </summary>
    public void CloseOtherTabs()
    {
        if (_activeTab is null)
            return;

        var tabsToClose = _tabs.Where(t => !ReferenceEquals(t, _activeTab)).ToList();
        foreach (var tab in tabsToClose)
        {
            if (!CloseTab(tab))
                return;
        }
    }

    /// <summary>
    /// Closes all tabs. Returns false when canceled by user.
    /// </summary>
    public bool CloseAllTabs()
    {
        var snapshot = _tabs.ToList();
        foreach (var tab in snapshot)
        {
            if (!CloseTab(tab))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Saves all dirty tabs. Returns false if user cancels a save prompt.
    /// </summary>
    public bool SaveAll()
    {
        foreach (var tab in _tabs)
        {
            if (!tab.IsDirty.Value)
                continue;

            if (string.IsNullOrEmpty(tab.FilePath))
            {
                if (!SaveUntitledTabWithPrompt(tab))
                    return false;
                continue;
            }

            DoSave(tab, tab.FilePath);
        }

        return true;
    }

    private bool CloseTab(EditorTab tab)
    {
        if (tab.IsDirty.Value)
        {
            // Yes = true, No = false, Cancel = null
            var result = MessageBox.AskYesNoCancel(
                $"Do you want to save changes to {tab.DisplayName}?",
                PromptIconKind.Question,
                string.Empty,
                _window);

            if (result is null)
                return false;
            if (result == true)
            {
                if (string.IsNullOrEmpty(tab.FilePath))
                {
                    if (!SaveUntitledTabWithPrompt(tab))
                        return false;
                }
                else
                {
                    DoSave(tab, tab.FilePath);
                }
            }
        }

        var index = _tabs.IndexOf(tab);
        if (index < 0) return true;

        UntrackOpenFile(tab.FilePath);

        _tabs.RemoveAt(index);
        _tabControl.RemoveTabAt(index);

        if (_tabs.Count > 0)
        {
            var newIndex = Math.Min(index, _tabs.Count - 1);
            _tabControl.SelectedIndex = newIndex;
        }
        else
        {
            _activeTab = null;
            _statusText.Value = "Ready";
            _cursorInfoText.Value = string.Empty;
        }

        return true;
    }

    /// <summary>
    /// Returns true if there are any unsaved tabs.
    /// </summary>
    public bool HasUnsavedChanges()
        => _tabs.Exists(t => t.IsDirty.Value);

    private void DoSave(EditorTab tab, string path)
    {
        var normalizedPath = NormalizePath(path);

        if (FileUtils.WriteFileContent(normalizedPath, tab.Content.Value))
        {
            var previousPath = tab.FilePath;
            tab.MarkSaved(normalizedPath);
            TrackOpenFile(tab, previousPath, normalizedPath);
            RefreshTabHeader(tab);
            _statusText.Value = $"Saved: {Path.GetFileName(normalizedPath)}";
        }
        else
        {
            _statusText.Value = $"Failed to save: {normalizedPath}";
        }
    }

    private void AddTabToControl(EditorTab tab)
    {
        _tabs.Add(tab);
        TrackOpenFile(tab, null, tab.FilePath);

        var editor = CreateEditorControl(tab);

        var headerLabel = new Label()
            .Text(tab.DisplayName)
            .FontSize(12);

        // Update header when dirty state changes
        tab.IsDirty.Subscribe(() =>
        {
            headerLabel.Text = tab.DisplayName;
        });

        var tabItem = new TabItem()
            .Header(headerLabel)
            .Content(editor);

        _tabControl.AddTab(tabItem);
        _tabControl.SelectedIndex = _tabs.Count - 1;
    }

    private MultiLineTextBox CreateEditorControl(EditorTab tab)
    {
        var textBox = new MultiLineTextBox()
            .BindText(tab.Content)
            .Wrap(false)
            .AcceptTab(true)
            .FontFamily("Consolas")
            .FontSize(14)
            .Padding(4)
            .OnTextChanged(_ =>
            {
                tab.UpdateDirtyState();
            })
            .ContextMenu(
                new ContextMenu(
                    new Menu()
                        .Item("Cut          Ctrl+X", () => { })
                        .Item("Copy         Ctrl+C", () => { })
                        .Item("Paste        Ctrl+V", () => { })
                        .Separator()
                        .Item("Select All   Ctrl+A", () => { })
                )
            );

        return textBox;
    }

    private void RefreshTabHeader(EditorTab tab)
    {
        // Dirty state subscription already handles this via IsDirty.Subscribe
        tab.IsDirty.NotifyChanged();
    }

    private void OnTabSelectionChanged(object? selectedIndexObject)
    {
        if (selectedIndexObject is not int selectedIndex)
            return;

        if (selectedIndex >= 0 && selectedIndex < _tabs.Count)
        {
            _activeTab = _tabs[selectedIndex];
            var name = string.IsNullOrEmpty(_activeTab.FilePath)
                ? _activeTab.DisplayName
                : _activeTab.FilePath;
            _statusText.Value = name;
        }
    }

    private bool SaveUntitledTabWithPrompt(EditorTab tab)
    {
        var path = FileDialog.SaveFile(new SaveFileDialogOptions
        {
            Title = "Save File As",
            Filter = FileUtils.GetAllFilesFilter(),
            OverwritePrompt = true,
            Owner = _window.Handle,
        });

        if (string.IsNullOrEmpty(path))
            return false;

        DoSave(tab, path);
        RefreshTabHeader(tab);
        return true;
    }

    private static string NormalizePath(string path)
        => Path.GetFullPath(path);

    private void UntrackOpenFile(string? path)
    {
        if (string.IsNullOrEmpty(path))
            return;

        _openFileTabs.Remove(NormalizePath(path));
    }

    private void TrackOpenFile(EditorTab tab, string? previousPath, string? currentPath)
    {
        if (!string.IsNullOrEmpty(previousPath))
        {
            _openFileTabs.Remove(NormalizePath(previousPath));
        }

        if (string.IsNullOrEmpty(currentPath))
            return;

        _openFileTabs[NormalizePath(currentPath)] = tab;
    }
}
