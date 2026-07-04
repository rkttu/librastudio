// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

using Aprillz.MewUI;
using Aprillz.MewUI.Controls;
using LibraStudio.Editor;
using LibraStudio.Project;

namespace LibraStudio.Shell;

/// <summary>
/// Builds the main application window and the Visual Studio–style layout for
/// LibraStudio: the Solution Explorer docked on the left, the editor document
/// well in the centre, and the Output window docked at the bottom — arranged with
/// draggable <see cref="SplitPanel"/> splitters so every region is resizable.
/// </summary>
public static class MainWindow
{
    private static EditorManager? _editorManager;
    private static SolutionExplorerView? _solutionExplorer;
    private static OutputView? _outputView;
    private static TabControl? _editorTabs;
    private static SolutionModel? _currentSolution;
    private static Window? _window;

    private static readonly ObservableValue<string> StatusText = new("Ready");
    private static readonly ObservableValue<string> CursorInfoText = new(string.Empty);

    /// <summary>
    /// Creates and returns the main LibraStudio window. When <paramref name="args"/>
    /// contains a path to a <c>.slnx</c> or <c>.csproj</c>, it is opened on startup.
    /// </summary>
    public static Window Create(string[]? args = null)
    {
        // Editor document well (tabs) — the centre region.
        _editorTabs = new TabControl()
            .Padding(0);

        _solutionExplorer = new SolutionExplorerView();
        _solutionExplorer.FileActivated += path => _editorManager?.OpenFilePath(path);

        _outputView = new OutputView();
        _outputView.AppendLine("LibraStudio ready.");
        _outputView.AppendLine("File → Open Solution/Project… to load a .slnx or .csproj.");

        // Editor (top) over Output (bottom), resizable.
        var editorOverOutput = new SplitPanel()
            .Vertical()
            .First(_editorTabs)
            .Second(_outputView.Root)
            .FirstLength(GridLength.Stars(76))
            .SecondLength(GridLength.Stars(24))
            .MinSecond(60)
            .SplitterThickness(6);

        // Solution Explorer (left) beside the editor/output stack (right), resizable.
        var workspace = new SplitPanel()
            .Horizontal()
            .First(_solutionExplorer.Root)
            .Second(editorOverOutput)
            .FirstLength(GridLength.Stars(22))
            .SecondLength(GridLength.Stars(78))
            .MinFirst(160)
            .SplitterThickness(6);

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

                        // Docking workspace fills the centre
                        workspace
                    )
            )
            .OnLoaded(InitializeWorkspace)
            .OnPreviewKeyDown(HandleKeyDown);

        _startupArgs = args;
        return _window;
    }

    private static string[]? _startupArgs;

    /// <summary>Returns the first command-line argument that is an existing .slnx/.csproj file.</summary>
    private static string? FindStartupPath(string[]? args)
    {
        if (args is null)
            return null;

        foreach (var arg in args)
        {
            var extension = Path.GetExtension(arg).ToLowerInvariant();
            if ((extension == ".slnx" || extension == ".csproj") && File.Exists(arg))
                return arg;
        }

        return null;
    }

    /// <summary>
    /// Wires up the editor once the window is loaded (its native handle is then
    /// available for file dialogs), and opens any startup solution.
    /// </summary>
    private static void InitializeWorkspace()
    {
        _editorManager = new EditorManager(
            _editorTabs!,
            StatusText,
            CursorInfoText,
            _window!);

        // Start with an empty document.
        _editorManager.NewFile();

        // Open a solution/project passed on the command line, if any.
        var startupPath = FindStartupPath(_startupArgs);
        if (startupPath is not null)
            LoadSolution(startupPath);
    }

    private static MenuBar BuildMenuBar()
    {
        return new MenuBar()
            .Items(
                new MenuItem("File").Menu(
                    new Menu()
                        .Item("Open Solution/Project…   Ctrl+Shift+O", () => OpenSolutionOrProject())
                        .Item("Close Solution", () => CloseSolution())
                        .Separator()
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
                            MessageBox.Notify(
                                "LibraStudio — A cross-platform .NET IDE\n\n" +
                                "Built with Aprillz.MewUI\n" +
                                "Licensed under GNU AGPL-3.0-or-later\n" +
                                "© 2026 rkttu",
                                PromptIconKind.Info,
                                string.Empty,
                                _window!)))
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

    /// <summary>
    /// Prompts for a <c>.slnx</c> or <c>.csproj</c> file, loads it, and populates
    /// the Solution Explorer and Output windows.
    /// </summary>
    private static void OpenSolutionOrProject()
    {
        var path = FileDialog.OpenFile(new OpenFileDialogOptions
        {
            Title = "Open Solution or Project",
            Filter = SolutionLoader.OpenFilter,
            Owner = _window!.Handle,
        });

        if (string.IsNullOrEmpty(path))
            return;

        LoadSolution(path);
    }

    private static void LoadSolution(string path)
    {
        var solution = SolutionLoader.Load(path);
        if (solution is null)
        {
            StatusText.Value = $"Failed to load: {Path.GetFileName(path)}";
            _outputView?.AppendLine($"ERROR: could not load '{path}'.");
            return;
        }

        _currentSolution = solution;
        _solutionExplorer?.Load(solution);
        _window!.Title = $"LibraStudio — {solution.Name}";

        var kind = solution.IsSingleProject ? "project" : "solution";
        _outputView?.AppendLine(
            $"Loaded {kind} '{solution.Name}' with {solution.Projects.Count} project(s):");
        foreach (var project in solution.Projects)
        {
            var tfm = string.IsNullOrEmpty(project.TargetFramework) ? "" : $" ({project.TargetFramework})";
            _outputView?.AppendLine(
                $"  - {project.Name}: {project.KindLabel}{tfm}, {project.SourceFiles.Count} source file(s)");
        }

        StatusText.Value = $"Loaded {solution.Name} ({solution.Projects.Count} project(s))";
    }

    private static void CloseSolution()
    {
        _currentSolution = null;
        _solutionExplorer?.Clear();
        _window!.Title = "LibraStudio";
        _outputView?.AppendLine("Solution closed.");
        StatusText.Value = "Ready";
    }

    private static void HandleKeyDown(KeyEventArgs e)
    {
        var ctrl = e.Modifiers.HasFlag(ModifierKeys.Control);
        var shift = e.Modifiers.HasFlag(ModifierKeys.Shift);
        var alt = e.Modifiers.HasFlag(ModifierKeys.Alt);

        if (ctrl && shift && !alt)
        {
            switch (e.Key)
            {
                case Key.O:
                    OpenSolutionOrProject();
                    e.Handled = true;
                    return;
                case Key.S:
                    _editorManager?.SaveAll();
                    e.Handled = true;
                    return;
                case Key.W:
                    _editorManager?.CloseAllTabs();
                    e.Handled = true;
                    return;
            }
        }

        if (_editorManager is null)
            return;

        if (ctrl && !shift && !alt)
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
        else if (ctrl && alt && !shift && e.Key == Key.S)
        {
            _editorManager.SaveFileAs();
            e.Handled = true;
        }
    }
}
