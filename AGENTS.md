# AGENTS.md — LibraStudio

> Instructions for AI coding agents working on the LibraStudio project.

---

## Project Overview

**LibraStudio** is a cross-platform .NET IDE built on [MewUI](https://github.com/aprillz/MewUI), a code-first, NativeAOT-friendly .NET GUI framework. It is **not** based on VS Code, Electron, or any web technology.

- **License:** GNU AGPL-3.0-or-later
- **Copyright:** © 2026 rkttu
- **Language:** C# 13 / .NET 10
- **UI Framework:** Aprillz.MewUI (NuGet: `Aprillz.MewUI` metapackage, v0.18+)
- **Target:** NativeAOT single-file executables for Windows and Linux

---

## Repository Structure

```text
librastudio.slnx              # Solution file (XML-based .slnx format)
LICENSE                        # GNU AGPL-3.0-or-later
WORKPLAN.md                    # Detailed development plan & phases
AGENTS.md                      # This file — agent guidelines
README.md                      # Project README

src/
  LibraStudio/                 # Main application (entry point)
  LibraStudio.Shell/           # Application shell (main window, menus, status bar)
  LibraStudio.Editor/          # Code editor engine (text buffer, rendering)
  LibraStudio.Editor.Controls/ # MewUI custom controls for the editor
  LibraStudio.LanguageClient/  # LSP (Language Server Protocol) client
  LibraStudio.DebugAdapter/    # DAP (Debug Adapter Protocol) client
  LibraStudio.Terminal/        # Integrated terminal emulator
  LibraStudio.Git/             # Git integration
  LibraStudio.NuGet/           # NuGet package management
  LibraStudio.Project/         # Solution/project model (.sln, .csproj parsing)
  LibraStudio.FileExplorer/    # File tree sidebar
  LibraStudio.Search/          # Find/replace, workspace search
  LibraStudio.Settings/        # User & workspace settings
  LibraStudio.Extensions/      # Extension host & public API
  LibraStudio.Common/          # Shared types, utilities, constants

tests/
  LibraStudio.Editor.Tests/
  LibraStudio.LanguageClient.Tests/
  LibraStudio.Common.Tests/
```

---

## MewUI Framework — Essential Knowledge

### What MewUI Is

MewUI is a **lightweight, code-first .NET GUI framework** designed for NativeAOT. Key characteristics:

- **No XAML** — UI trees are built with fluent C# markup
- **Retained layout tree** with Measure/Arrange/Render pipeline (similar to WPF concepts)
- **Cross-platform:** Win32 (Windows), X11 (Linux), macOS — all implemented (Wayland planned)
- **Graphics backends:** Direct2D & GDI (Windows), MewVG (OpenGL on Win32/X11, Metal on macOS) — separate NuGet packages
- **AOT-friendly:** No reflection-based data binding; uses `ObservableValue<T>` and delegates
- **MIT licensed** (by Aprillz)

### Available Controls

| Control | Usage Pattern |
| --------- | -------------- |
| `Window` | `new Window().Title("...").Size(w, h).Content(...)` |
| `Button` | `new Button().Content("Click").OnClick(() => ...)` |
| `Label` | `new Label().Text("Hello").FontSize(16).Bold()` |
| `TextBox` | `new TextBox().Placeholder("...").BindText(observable)` |
| `MultiLineTextBox` | `new MultiLineTextBox().Wrap(true).AcceptTab(true)` |
| `CheckBox` | `new CheckBox().Text("Option").BindIsChecked(obs)` |
| `RadioButton` | `new RadioButton().Text("Choice")` |
| `ToggleSwitch` | `new ToggleSwitch()` |
| `ComboBox` | `new ComboBox().Items("A", "B").SelectedIndex(0)` |
| `ListBox` | `new ListBox().Items("X", "Y").Height(120)` |
| `TreeView` | `new TreeView()` |
| `GridView` | `new GridView()` |
| `Slider` | `new Slider().Minimum(0).Maximum(100).Value(50)` |
| `ProgressBar` | `new ProgressBar().Value(0.5)` |
| `TabControl` | `new TabControl().TabItems(new TabItem().Header("Tab1").Content(...))` |
| `GroupBox` | `new GroupBox().Header("Group").Content(...)` |
| `ScrollViewer` | `new ScrollViewer().VerticalScroll(ScrollMode.Auto).Content(...)` |
| `MenuBar` | `new MenuBar().Items(new MenuItem("File").Menu(new Menu().Item("New", () => ...)))` |
| `ContextMenu` | `new ContextMenu(new Menu().Item("Copy", () => ...).Separator().Item("Select All", () => ...))` — built from a `Menu` in 0.18.x |
| `Image` | `new Image().Source(imageSource).Width(100)` |
| `Border` | `new Border().BorderThickness(1).CornerRadius(8).Child(...)` |
| `Expander` | `new Expander().Header("Section").Content(...)` |
| `NumericUpDown` | `new NumericUpDown().Minimum(0).Maximum(100).BindValue(obs)` |
| `SplitPanel` | resizable two-pane splitter (use for editor splits / panel resize) |

> **Message boxes (0.18.x):** use the themed managed API —
> `MessageBox.AskYesNoCancel(msg, PromptIconKind.Question, detail, ownerWindow)`
> returns `bool?` (Yes = `true`, No = `false`, Cancel = `null`); `MessageBox.Notify(...)`
> for info dialogs. The owner is a `Window`, not an `IntPtr`.
>
> **Docking:** for tool-window docking, prefer the `Aprillz.MewUI.MewDock`
> extension over a bespoke docking engine.

### Layout Panels

| Panel | Usage |
| ------- | ------- |
| `StackPanel` | `new StackPanel().Vertical().Spacing(8).Children(...)` |
| `DockPanel` | `new DockPanel().LastChildFill().Children(elem.DockTop(), ...)` |
| `Grid` | `new Grid().Columns("Auto,*").Rows("Auto,*").Children(...)` |
| `UniformGrid` | `new UniformGrid().Columns(3).Children(...)` |
| `WrapPanel` | `new WrapPanel().Children(...)` |
| `Canvas` | `new Canvas().Children(elem.CanvasPosition(10, 20))` |

### Application Lifecycle

```csharp
// MewUI 0.18+: explicitly register ONE platform host + ONE graphics backend.
// Each backend Register() only wires the graphics factory — the platform host
// is a separate registration. (The old Application.DefaultGraphicsBackend enum
// was removed.)
if (OperatingSystem.IsWindows())
{
    Win32Platform.Register();      // Aprillz.MewUI.Platform.Win32
    Direct2DBackend.Register();    // Aprillz.MewUI.Backend.Direct2D
}
else
{
    X11Platform.Register();        // Aprillz.MewUI.Platform.X11
    MewVGX11Backend.Register();    // Aprillz.MewUI.Backend.MewVG.X11 (OpenGL)
}

// Optional: set theme (must be set before the app starts)
ThemeManager.Default = ThemeVariant.Dark;
ThemeManager.DefaultAccent = Accent.Blue;

// Create and run
var window = new Window()
    .Title("LibraStudio")
    .Resizable(1280, 800)
    .Content(BuildMainLayout());

Application.Run(window);
```

### Creating Custom Controls

To create custom controls (e.g., the code editor), subclass `Control` and override:

```csharp
public class CodeEditor : Control
{
    protected override Size MeasureContent(Size availableSize) { ... }
    protected override void ArrangeContent(Rect bounds) { ... }
    protected override void OnRender(IGraphicsContext context) { ... }
    protected override void OnKeyDown(KeyEventArgs e) { ... }
    protected override void OnMouseDown(MouseButtonEventArgs e) { ... }
}
```

Key rendering operations on `IGraphicsContext`:

- `DrawText(text, bounds, font, color, hAlign, vAlign, wrapping)`
- `DrawLine(p1, p2, color, thickness)`
- `FillRect(rect, color)`
- `DrawRect(rect, color, thickness)`
- `Save()` / `Restore()` / `SetClip(rect)` for clipping

### Data Binding

MewUI uses `ObservableValue<T>` (not INotifyPropertyChanged):

```csharp
var name = new ObservableValue<string>("default");
new TextBox().BindText(name);                         // Two-way
new Label().BindText(name);                           // One-way
new Label().BindText(name, v => $"Hello, {v}!");      // One-way with converter
new Button().BindIsEnabled(isReady);                  // One-way
```

---

## Coding Standards

### General Rules

1. **All code must be NativeAOT-compatible:**
   - No `System.Reflection.Emit`
   - No `Type.GetType(string)` with dynamic type names
   - Use `System.Text.Json` source generators for all JSON serialization
   - No `dynamic` keyword
   - Mark trim-unsafe code with `[RequiresUnreferencedCode]` if unavoidable

2. **C# conventions:**
   - Use file-scoped namespaces
   - Use primary constructors where appropriate
   - Prefer `readonly` and immutable types
   - Use `sealed` on classes not designed for inheritance
   - Use `internal` by default; only `public` for extension API

3. **Naming:**
   - PascalCase for public members, types, methods
   - camelCase for private fields (no underscore prefix, but `_` is allowed for backing fields)
   - UPPER_SNAKE_CASE only for native interop constants
   - Prefix interfaces with `I`

4. **Nullable reference types:** Enabled project-wide. No `#nullable disable`.

5. **No XAML, no WPF, no WinForms:** All UI is built with MewUI fluent C# markup.

6. **Copyright header:** Include in all new source files:

   ```csharp
   // Copyright 2026 rkttu
  // Licensed under the GNU Affero General Public License v3.0 or later
   ```

### Project Configuration

Every `.csproj` should include:

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <Nullable>enable</Nullable>
  <ImplicitUsings>enable</ImplicitUsings>
  <LangVersion>latest</LangVersion>
</PropertyGroup>
```

The main application project additionally:

```xml
<PropertyGroup>
  <OutputType>WinExe</OutputType>
  <PublishAot>true</PublishAot>
  <TrimMode>full</TrimMode>
</PropertyGroup>
```

### Testing

- Use **xUnit** for unit tests
- Use **NSubstitute** for mocking (AOT-compatible)
- Test projects should target `net10.0`
- Test file naming: `{ClassUnderTest}Tests.cs`
- Focus on testing:
  - Text buffer operations (insert, delete, undo, redo)
  - Tokenizer/syntax highlighting
  - LSP/DAP message parsing
  - Settings serialization
  - Command dispatch

---

## Key Design Decisions

### Text Buffer

Use a **piece table** data structure for the editor buffer:

- Original buffer (read-only, memory-mapped for large files)
- Add buffer (append-only for insertions)
- Piece table (list of `{source, start, length}` descriptors)
- O(log n) insert/delete with balanced tree indexing

### LSP Integration

- Communicate via **JSON-RPC over stdin/stdout**
- Run language servers as child processes
- Async message pump on a background thread
- Use `System.IO.Pipelines` for efficient stream parsing
- Support capability negotiation per LSP spec

### DAP Integration

- Similar to LSP but over Debug Adapter Protocol
- Support launch and attach configurations
- Store debug configurations in a project-local JSON file

### Settings

- JSON-based, AOT-safe (source-generated serializers)
- Two-level: user settings (global) + workspace settings (per folder)
- Schema-validated with defaults
- Hot-reload on file change

### Extension System

- Extensions are .NET assemblies loaded via `AssemblyLoadContext`
- Each extension runs in an isolated load context
- Extension manifest: JSON file declaring commands, menus, languages, themes
- Public API: `LibraStudio.Extensions.Api` assembly (stable, versioned)

---

## Workflow for Agents

### Before Starting Any Task

1. Read [WORKPLAN.md](WORKPLAN.md) to understand the current phase and priorities
2. Check existing code to avoid duplicating functionality
3. Verify your changes are NativeAOT-compatible

### When Creating New Projects

1. Add the project to `librastudio.slnx`
2. Follow the project configuration template above
3. Add project references (not package references) for internal dependencies
4. Place the project under `src/` (or `tests/` for test projects)

### When Creating Custom MewUI Controls

1. Subclass `Control` (or `FrameworkElement` for non-interactive elements)
2. Override `MeasureContent`, `ArrangeContent`, `OnRender`
3. Use `IGraphicsContext` for all drawing
4. Respect `Theme` for colors — never hardcode colors
5. Handle DPI scaling via `DpiScale` property
6. Call `InvalidateVisual()` when visual state changes
7. Call `InvalidateMeasure()` when size-affecting properties change

### When Implementing Protocol Handlers (LSP/DAP)

1. Define message types as `record` or `sealed class` with `[JsonSerializable]`
2. Use `System.Text.Json` source generators
3. Handle the protocol on a background thread
4. Marshal UI updates to the dispatcher:

   ```csharp
   Application.Current.Dispatcher.InvokeAsync(() => { /* update UI */ });
   ```

### When Adding Dependencies

1. Prefer dependencies that are AOT-compatible
2. If a dependency is not AOT-safe, evaluate a CLI wrapper approach
3. Document any new dependency in the WORKPLAN.md dependencies table
4. Pin dependency versions explicitly

### Commit Messages

Use [Conventional Commits](https://www.conventionalcommits.org/):

```text
feat(editor): add multi-cursor selection support
fix(lsp): handle null response from completion provider
docs: update WORKPLAN with Phase 3 progress
refactor(shell): extract command palette into separate control
test(editor): add piece-table insert/delete tests
```

---

## Platform-Specific Notes

### Windows

- Platform host: `Win32PlatformHost` — `Win32Platform.Register()`
- Backend: `Direct2DBackend.Register()` (GPU); `GdiBackend` / `MewVGWin32Backend` also available
- Terminal: Use ConPTY API for pseudo-terminal
- File dialogs: Use `IFileDialogService` (Win32 native dialogs)

### Linux

- Platform host: `X11PlatformHost` — `X11Platform.Register()`
- Backend: `MewVGX11Backend.Register()` (MewVG / OpenGL)
- Terminal: Use `forkpty()` via P/Invoke
- Dialog dependencies: `zenity` (GNOME) or `kdialog` (KDE)
- Font rendering: FreeType via MewVG/OpenGL backend

### macOS

- Platform host: `MacOSPlatformHost` — `MacOSPlatform.Register()`
- Backend: `MewVGMacOSBackend.Register()` (MewVG / Metal)
- Now implemented in MewUI 0.18.x (still pre-1.0; test before relying on it)

---

## File Header Template

For all new `.cs` files:

```csharp
// Copyright 2026 rkttu
// Licensed under the GNU Affero General Public License v3.0 or later

namespace LibraStudio.{Module};

// ...
```

---

## Quick Reference

| Action | How |
| -------- | ----- |
| Build | `dotnet build` |
| Run | `dotnet run --project src/LibraStudio` |
| Test | `dotnet test` |
| Publish (AOT) | `dotnet publish -c Release src/LibraStudio` |
| Add project to solution | Edit `librastudio.slnx` |
| Add NuGet package | `dotnet add <project> package <name>` |

---

## Contact

- **Maintainer:** rkttu
- **License:** GNU AGPL-3.0-or-later
- **MewUI upstream:** <https://github.com/aprillz/MewUI>

---

*When in doubt, refer to the [WORKPLAN.md](WORKPLAN.md) for priorities and the MewUI docs for framework usage.*
