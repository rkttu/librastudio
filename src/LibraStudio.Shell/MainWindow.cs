// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

using Aprillz.MewUI;
using Aprillz.MewUI.Controls;
using LibraStudio.Editor;

namespace LibraStudio.Shell;

/// <summary>
/// Builds the main application window and top-level layout for LibraStudio.
/// </summary>
public static class MainWindow
{
    private static EditorManager? _editorManager;
    private static Window? _window;
    private static readonly ObservableValue<string> StatusText = new("Ready");
    private static readonly ObservableValue<string> CursorInfoText = new(string.Empty);

    /// <summary>
    /// Creates and returns the main LibraStudio window.
    /// </summary>
    public static Window Create()
    {
        // TabControl for editor tabs (will be populated by EditorManager)
        var tabControl = new TabControl()
            .Padding(0);

        _window = new Window()
            .Title("LibraStudio")
            .Resizable(1280, 800)
            .Padding(0)
            .Content(
                new DockPanel()
                    .LastChildFill()
                    .Children(
                        // Menu bar at top
                        BuildMenuBar().DockTop(),

                        // Status bar at bottom
                        BuildStatusBar().DockBottom(),

                        // Sidebar on the left
                        BuildSidebar().DockLeft(),

                        // Main editor area fills center
                        tabControl
                    )
            )
            .OnLoaded(() =>
            {
                // Initialize the editor manager after window is loaded
                _editorManager = new EditorManager(
                    tabControl,
                    StatusText,
                    CursorInfoText,
                    _window!.Handle);

                // Open a new untitled tab by default
                _editorManager.NewFile();
            })
            .OnPreviewKeyDown(e => HandleKeyDown(e));

        return _window;
    }

    private static MenuBar BuildMenuBar()
    {
        return new MenuBar()
            .Items(
                new MenuItem("File").Menu(
                    new Menu()
                        .Item("New              Ctrl+N", () => _editorManager?.NewFile())
                        .Item("Open…          Ctrl+O", () => _editorManager?.OpenFile())
                        .Separator()
                        .Item("Save             Ctrl+S", () => _editorManager?.SaveFile())
                        .Item("Save All      Ctrl+Shift+S", () => _editorManager?.SaveAll())
                        .Item("Save As…      Ctrl+Alt+S", () => _editorManager?.SaveFileAs())
                        .Separator()
                        .Item("Close Tab     Ctrl+W", () => _editorManager?.CloseActiveTab())
                        .Item("Close Others", () => _editorManager?.CloseOtherTabs())
                        .Item("Close All     Ctrl+Shift+W", () => _editorManager?.CloseAllTabs())
                        .Separator()
                        .Item("Exit              Alt+F4", () =>
                        {
                            if (_editorManager is null || _editorManager.CloseAllTabs())
                            {
                                Application.Quit();
                            }
                        })),

                new MenuItem("Edit").Menu(
                    new Menu()
                        .Item("Undo             Ctrl+Z", () => { })
                        .Item("Redo             Ctrl+Y", () => { })
                        .Separator()
                        .Item("Cut                Ctrl+X", () => { })
                        .Item("Copy             Ctrl+C", () => { })
                        .Item("Paste             Ctrl+V", () => { })
                        .Separator()
                        .Item("Select All      Ctrl+A", () => { })),

                new MenuItem("Help").Menu(
                    new Menu()
                        .Item("About", () =>
                            MessageBox.Show(
                                0,
                                "LibraStudio — A cross-platform .NET IDE\n\n" +
                                "Built with Aprillz.MewUI\n" +
                                "Licensed under GNU AGPL-3.0-or-later\n" +
                                "© 2026 rkttu",
                                "About LibraStudio",
                                MessageBoxButtons.Ok,
                                MessageBoxIcon.Information)))
            );
    }

    private static Border BuildStatusBar()
    {
        return new Border()
            .WithTheme((t, b) => b
                .Background(t.Palette.ContainerBackground)
                .BorderBrush(t.Palette.ControlBorder))
            .BorderThickness(1)
            .Child(
                new DockPanel()
                    .LastChildFill()
                    .Children(
                        new Label()
                            .BindText(CursorInfoText)
                            .Padding(8, 4)
                            .FontSize(12)
                            .FontFamily("Consolas")
                            .DockRight(),

                        new Label()
                            .BindText(StatusText)
                            .Padding(8, 4)
                            .FontSize(12)
                    )
            );
    }

    private static Border BuildSidebar()
    {
        return new Border()
            .Width(280)
            .WithTheme((t, b) => b
                .Background(t.Palette.ContainerBackground)
                .BorderBrush(t.Palette.ControlBorder))
            .BorderThickness(1)
            .Child(
                new DockPanel()
                    .LastChildFill()
                    .Children(
                        new Label()
                            .Text("Explorer")
                            .Padding(10, 8)
                            .FontSize(13)
                            .Bold()
                            .DockTop(),

                        new Border()
                            .WithTheme((t, b) => b
                                .Background(t.Palette.ContainerBackground)
                                .BorderBrush(t.Palette.ControlBorder))
                            .BorderThickness(1)
                            .Margin(8)
                            .Child(
                                new ScrollViewer()
                                    .VerticalScroll(ScrollMode.Auto)
                                    .Content(
                                        new StackPanel()
                                            .Vertical()
                                            .Spacing(4)
                                            .Padding(8)
                                            .Children(
                                                new Label().Text("No folder opened"),
                                                new Label().Text("Open Folder (Phase 3)").FontSize(12),
                                                new Label().Text("Solution Explorer (Phase 3)").FontSize(12)
                                            )
                                    )
                            )
                    )
            );
    }

    private static void HandleKeyDown(KeyEventArgs e)
    {
        if (_editorManager is null) return;

        var ctrl = e.Modifiers.HasFlag(ModifierKeys.Control);
        var shift = e.Modifiers.HasFlag(ModifierKeys.Shift);

        if (ctrl && !shift)
        {
            switch (e.Key)
            {
                case Key.N:
                    _editorManager.NewFile();
                    e.Handled = true;
                    break;
                case Key.O:
                    _editorManager.OpenFile();
                    e.Handled = true;
                    break;
                case Key.S:
                    _editorManager.SaveFile();
                    e.Handled = true;
                    break;
                case Key.W:
                    _editorManager.CloseActiveTab();
                    e.Handled = true;
                    break;
            }
        }
        else if (ctrl && shift)
        {
            switch (e.Key)
            {
                case Key.S:
                    _editorManager.SaveAll();
                    e.Handled = true;
                    break;
                case Key.W:
                    _editorManager.CloseAllTabs();
                    e.Handled = true;
                    break;
            }
        }
        else if (ctrl && e.Modifiers.HasFlag(ModifierKeys.Alt))
        {
            switch (e.Key)
            {
                case Key.S:
                    _editorManager.SaveFileAs();
                    e.Handled = true;
                    break;
            }
        }
    }
}
