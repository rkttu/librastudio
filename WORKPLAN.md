# LibraStudio — Work Plan

> A cross-platform .NET IDE built on top of the [MewUI](https://github.com/aprillz/MewUI) GUI framework.
>
> **License:** GNU AGPL-3.0-or-later — **Copyright © 2026 rkttu**

---

## 1. Vision & Goals

LibraStudio aims to be a **lightweight, cross-platform, native .NET IDE** that is *not* based on VS Code or Electron. Instead, it leverages **Aprillz.MewUI**, a code-first, NativeAOT-friendly .NET GUI framework, delivering:

| Goal | Description |
| ------ | ------------- |
| **Native Performance** | NativeAOT-compiled, sub-second startup, low memory footprint |
| **Cross-Platform** | Windows (Win32 + Direct2D/GDI/MewVG), Linux (X11 + MewVG/OpenGL), macOS (Metal via MewVG) |
| **Self-Contained** | Single executable distribution with no runtime dependency |
| **Extensible** | Plugin/extension model for language services, themes, and tool windows |
| **Modern Editing** | Syntax highlighting, code completion, diagnostics, multi-caret editing |
| **Integrated Tooling** | Terminal, debugger, Git, NuGet, solution/project management |

---

## 2. Technology Stack

| Layer | Technology |
| ------- | ----------- |
| UI Framework | [Aprillz.MewUI](https://github.com/aprillz/MewUI) **v0.18+** (NuGet: `Aprillz.MewUI` all-in-one metapackage; publish-time backend selection via `-p:MewUIBackend=`) |
| Language | C# 13 / .NET 10 |
| Graphics | Direct2D (Windows), MewVG/OpenGL (Windows/Linux), MewVG/Metal (macOS), GDI (fallback) |
| Text Engine | Custom text buffer + MewUI `MultiLineTextBox` / custom `TextEditor` control |
| Language Server | LSP (Language Server Protocol) client |
| Debug Adapter | DAP (Debug Adapter Protocol) client |
| Build System | `dotnet` CLI integration, MSBuild |
| Source Control | libgit2sharp or Git CLI |
| Package Manager | NuGet client libraries |
| Serialization | System.Text.Json (AOT-safe) |
| Compilation | NativeAOT (`PublishAot=true`, `TrimMode=full`) |

---

## 3. MewUI Framework — Current Capabilities

Understanding the framework's current state is essential for planning. The
project currently targets **Aprillz.MewUI 0.18.1** (upgraded from 0.10.6). The
snapshot below reflects the 0.18.x API surface.

### 3.1 Available Controls

| Category | Controls |
| ---------- | ---------- |
| Basic | `Button`, `ToggleButton`, `Label`, `TextBlock`, `Image` |
| Text Input | `TextBox` (single-line), `MultiLineTextBox` (multi-line with scrollbars), `PasswordBox` |
| Selection | `CheckBox`, `RadioButton`, `ToggleSwitch`, `ComboBox`, `ListBox` |
| Numeric / Pickers | `Slider`, `NumericUpDown`, `ColorPicker`, `DatePicker`, `Calendar` |
| Data | `TreeView`, `GridView` |
| Range / Progress | `ProgressBar`, `ProgressRing` |
| Container | `TabControl`, `GroupBox`, `Expander`, `ScrollViewer`, `Border` |
| Menu / Popup | `MenuBar`, `ContextMenu`, `ToolTip` |
| Top-Level | `Window`, `DispatcherTimer` |

> **New since 0.10.6:** `ToggleButton`, `TextBlock`, `PasswordBox`,
> `NumericUpDown`, `ColorPicker`, `DatePicker`, `Calendar`, `ProgressRing`,
> `Expander`, and the `SplitPanel` layout panel.

### 3.2 Layout Panels

`Grid`, `StackPanel`, `DockPanel`, `UniformGrid`, `WrapPanel`, `Canvas`, `SplitPanel` (draggable splitter)

### 3.3 Platform Hosts

| Platform | Host | Registration | Status |
| ---------- | ------ | ------------ | -------- |
| Windows | `Win32PlatformHost` | `Win32Platform.Register()` | ✅ Implemented |
| Linux | `X11PlatformHost` | `X11Platform.Register()` | ✅ Implemented |
| macOS | `MacOSPlatformHost` (Metal) | `MacOSPlatform.Register()` | ✅ Implemented |
| Linux (Wayland) | — | — | 🔲 Planned |

> **Registration model changed in 0.18.x.** The old `Application.DefaultGraphicsBackend`
> enum is gone. The app must now explicitly register **one platform host** and
> **one graphics backend** at startup (see `src/LibraStudio/Program.cs`).

### 3.4 Graphics Backends

Backends are now separate NuGet packages, pulled in transitively by the
`Aprillz.MewUI` metapackage and filtered at publish time via `-p:MewUIBackend=`.

| Backend | Platform | NuGet Package | Registration |
| --------- | ---------- | --------------- | -------------- |
| Direct2D (GPU) | Windows | `Aprillz.MewUI.Backend.Direct2D` | `Direct2DBackend.Register()` |
| GDI | Windows | `Aprillz.MewUI.Backend.Gdi` | `GdiBackend.Register()` |
| MewVG (OpenGL) | Windows | `Aprillz.MewUI.Backend.MewVG.Win32` | `MewVGWin32Backend.Register()` |
| MewVG (OpenGL) | Linux | `Aprillz.MewUI.Backend.MewVG.X11` | `MewVGX11Backend.Register()` |
| MewVG (Metal) | macOS | `Aprillz.MewUI.Backend.MewVG.MacOS` | `MewVGMacOSBackend.Register()` |

*MewVG is a managed port of NanoVG (OpenGL on Windows/Linux, Metal on macOS).*

### 3.5 MewUI Extensions (optional add-on packages)

Several capabilities LibraStudio needs are now shipped as first-party MewUI
extensions rather than requiring fully custom controls:

| Extension | NuGet Package | Relevance to LibraStudio |
| ----------- | --------------- | -------------------------- |
| **MewDock** | `Aprillz.MewUI.MewDock` | Visual Studio–style docking (tool windows, tabs, splits) → **Phase 8 docking**. ⚠️ In 0.18.1 tool-pane content did not render composite/virtualized controls (e.g. `TreeView`); LibraStudio currently uses `SplitPanel`-based docking instead — revisit on a later release. |
| SVG | `Aprillz.MewUI.Svg` | Pure-C# SVG rendering → file-type / tool icons |
| Skia | `Aprillz.MewUI.Skia` | SkiaCanvas with GPU interop → custom rendering surfaces |
| MewCharts | `Aprillz.MewUI.MewCharts` | Cartesian/Pie/Polar charts → diagnostics / profiling views |
| WebView2 | `Aprillz.MewUI.WebView2.Win32` | Embedded WebView2 (Windows) → Markdown/doc preview, welcome page |

### 3.6 Key Framework Features

- Fluent C# markup (no XAML)
- `ObservableValue<T>` reactive, delegate-based binding (AOT-safe, no reflection)
- Theme system (Light/Dark + accent colors) via `ThemeManager`; runtime theme/accent switching
- Named styles / `StyleSheet` (app-level and per-subtree)
- Measure/Arrange/Render layout pipeline
- Animation clock synchronized with the render loop
- DPI-aware rendering with pixel snapping
- Clipboard, file dialogs, and **themed managed message boxes** (`MessageBox.AskYesNoCancel`, `Notify`, `Prompt`) plus `NativeMessageBox`
- Keyboard/mouse input handling; `KeyGesture` shortcut model
- Undo/redo in text controls
- Context menu support (built from a `Menu` model)
- Experimental hot reload

### 3.7 Framework Gaps (Still Requires Custom Implementation)

- No syntax-highlighted / styled-text code editor control
- No file-system-aware tree (base `TreeView` exists, needs FS integration + icons)
- No virtual scrolling for very large documents
- No rich text / token-styled text rendering in the editor
- No editor minimap
- IME composition handling details unverified for an editor use case
- No drag-and-drop of documents between dock regions (MewDock covers panel docking)

> **Resolved since 0.10.6:** basic docking and split panels are now available
> (`SplitPanel` + the `MewDock` extension), so a fully bespoke docking engine is
> no longer required — see §6.

---

## 4. Architecture

```text
┌─────────────────────────────────────────────────────────────┐
│                        LibraStudio                          │
├──────────┬──────────┬──────────┬──────────┬─────────────────┤
│  Shell   │  Editor  │ Services │ Platform │   Extensions    │
│          │          │          │          │                 │
│ MainWin  │ TextEdit │ LSP      │ FileIO   │ Plugin Host     │
│ MenuBar  │ Syntax   │ DAP      │ Process  │ Extension API   │
│ StatusBar│ Gutter   │ Git      │ Terminal │ Theme Provider  │
│ ToolBar  │ Minimap  │ NuGet    │ Settings │ Language Ext    │
│ Panels   │ TabMgr   │ Build    │ Keymap   │ Tool Windows    │
│ Docking  │ Search   │ Diag     │ Persist  │                 │
└──────────┴──────────┴──────────┴──────────┴─────────────────┘
          │                        │
          ▼                        ▼
┌───────────────────┐   ┌───────────────────┐
│   Aprillz.MewUI   │   │   .NET Runtime    │
│ (UI Framework)    │   │   / NativeAOT     │
└───────────────────┘   └───────────────────┘
```

### 4.1 Solution Structure

```text
librastudio.slnx
│
├── src/
│   ├── LibraStudio/                        # Main application entry point
│   ├── LibraStudio.Shell/                  # Application shell (main window, menu, status bar)
│   ├── LibraStudio.Editor/                 # Code editor component
│   │   ├── TextBuffer/                     # Piece table / rope text buffer
│   │   ├── SyntaxHighlighting/             # Tokenizer + syntax coloring
│   │   ├── Gutter/                         # Line numbers, breakpoint markers
│   │   ├── Selection/                      # Multi-cursor, selection rendering
│   │   └── Folding/                        # Code folding
│   ├── LibraStudio.Editor.Controls/        # MewUI custom controls for editor
│   ├── LibraStudio.LanguageClient/         # LSP client implementation
│   ├── LibraStudio.DebugAdapter/           # DAP client implementation
│   ├── LibraStudio.Terminal/               # Integrated terminal emulator
│   ├── LibraStudio.Git/                    # Git integration
│   ├── LibraStudio.NuGet/                  # NuGet package management
│   ├── LibraStudio.Project/                # Solution/project model (.sln, .csproj)
│   ├── LibraStudio.FileExplorer/           # File tree sidebar
│   ├── LibraStudio.Search/                 # Find/replace, file search
│   ├── LibraStudio.Settings/               # User/workspace settings
│   ├── LibraStudio.Extensions/             # Extension host & API
│   └── LibraStudio.Common/                 # Shared types, utilities
│
├── tests/
│   ├── LibraStudio.Editor.Tests/
│   ├── LibraStudio.LanguageClient.Tests/
│   └── LibraStudio.Common.Tests/
│
├── docs/
│   ├── architecture.md
│   ├── extension-api.md
│   └── contributing.md
│
├── WORKPLAN.md
├── AGENTS.md
├── LICENSE
├── README.md
└── librastudio.slnx
```

---

## 5. Development Phases

### Phase 0 — Foundation (Weeks 1–4)

**Objective:** Establish the project skeleton, build infrastructure, and verify MewUI integration.

| # | Task | Details |
| --- | ------ | --------- |
| 0.1 | Project scaffolding | Create solution, projects, directory structure |
| 0.2 | CI/CD pipeline | GitHub Actions: build, test, publish for Win/Linux |
| 0.3 | MewUI integration proof | Minimal app with `Window`, `DockPanel`, `TabControl`, `MenuBar` |
| 0.4 | Application shell | Main window with top menu, status bar, sidebar, center editor area |
| 0.5 | Theme system | Dark/light theme toggle, accent color, persist preference |
| 0.6 | Settings infrastructure | JSON-based settings (user + workspace), keybindings |
| 0.7 | Command system | Command palette, keybinding dispatch, ICommand abstraction |

**Deliverable:** Application launches, shows themed shell with placeholder panels.

---

### Phase 1 — Code Editor Core (Weeks 5–12)

**Objective:** Build a high-performance text editor control on top of MewUI.

| # | Task | Details |
| --- | ------ | --------- |
| 1.1 | Text buffer | Piece-table or rope data structure for O(log n) edits |
| 1.2 | Custom editor control | Subclass MewUI `Control`; own Measure/Arrange/Render cycle |
| 1.3 | Text rendering | Character-level layout with font metrics via `IGraphicsContext` |
| 1.4 | Scrolling | Virtual scrolling (render only visible lines), smooth scroll |
| 1.5 | Caret & selection | Single and multi-cursor support, block selection |
| 1.6 | Keyboard input | Character input, shortcuts, IME support |
| 1.7 | Line numbers gutter | Gutter panel with line numbers, current-line highlight |
| 1.8 | Undo/redo | Operation-based undo stack with grouping |
| 1.9 | Word wrap | Optional soft-wrap mode |
| 1.10 | Large file support | Memory-mapped file loading, lazy line indexing |
| 1.11 | Copy/cut/paste | Clipboard integration via `IClipboardService` |
| 1.12 | Find & replace | In-file search with regex, highlights, replace all |

**Deliverable:** Full-featured code editor control that can open, edit, and save files.

---

### Phase 2 — Syntax Highlighting & Language Support (Weeks 13–18)

**Objective:** Add syntax coloring including an LSP client for language intelligence.

| # | Task | Details |
| --- | ------ | --------- |
| 2.1 | Token model | Token types (keyword, string, comment, etc.) with spans |
| 2.2 | TextMate grammar | Parse `.tmLanguage` / `.tmGrammar` files for tokenization |
| 2.3 | Incremental tokenizer | Re-tokenize only changed lines |
| 2.4 | Theme tokens | Map token types to theme colors |
| 2.5 | LSP client | JSON-RPC over stdio/pipe; `initialize`, `textDocument/*` |
| 2.6 | Diagnostics | Squiggly underlines, error/warning markers in gutter |
| 2.7 | Auto-completion | Completion popup (use `ContextMenu`-style overlay) |
| 2.8 | Hover info | Tooltip on hover with type/doc info |
| 2.9 | Go to definition | Navigate to symbol definition |
| 2.10 | Symbol outline | Document symbols sidebar |
| 2.11 | Code actions | Quick-fix light-bulb menu |
| 2.12 | Signature help | Parameter hint popup |

**Deliverable:** C# and JSON syntax highlighting; C# intelligence via OmniSharp/Roslyn LSP.

---

### Phase 3 — File Explorer & Project System (Weeks 19–24)

**Objective:** Build file navigation, solution/project model, and build integration.

| # | Task | Details |
| --- | ------ | --------- |
| 3.1 | File explorer tree | TreeView-based sidebar with file system integration |
| 3.2 | File icons | Map file extensions to icon glyphs or small bitmaps |
| 3.3 | File operations | New, rename, delete, move files via context menu |
| 3.4 | Solution model | Parse `.sln`/`.slnx`/`.csproj` files |
| 3.5 | Project tree | Solution Explorer with project hierarchy |
| 3.6 | Build integration | Invoke `dotnet build` / `dotnet run`, capture output |
| 3.7 | Error list | Parse MSBuild output, show errors in panel |
| 3.8 | Output panel | Build output, log output |
| 3.9 | File watchers | `FileSystemWatcher` for external changes |
| 3.10 | Recent files | MRU list, startup screen |

**Deliverable:** Open folders/solutions, browse files, build projects, see errors.

---

### Phase 4 — Integrated Terminal (Weeks 25–28)

**Objective:** Embed a terminal emulator inside the IDE.

| # | Task | Details |
| --- | ------ | --------- |
| 4.1 | PTY abstraction | Platform-specific pseudo-terminal (ConPTY on Windows, pty on Linux) |
| 4.2 | VT100 parser | Parse ANSI/VT escape sequences for rendering |
| 4.3 | Terminal control | Custom MewUI control: character grid + scrollback |
| 4.4 | Shell integration | Launch default shell (PowerShell, bash, zsh) |
| 4.5 | Multiple terminals | Tab-based terminal management |
| 4.6 | Copy/paste | Terminal clipboard integration |

**Deliverable:** Functional integrated terminal with ANSI color support.

---

### Phase 5 — Debugging (Weeks 29–34)

**Objective:** Integrate Debug Adapter Protocol for .NET debugging.

| # | Task | Details |
| --- | ------ | --------- |
| 5.1 | DAP client | JSON-based Debug Adapter Protocol client |
| 5.2 | Breakpoints | Set/remove breakpoints in gutter, persist across sessions |
| 5.3 | Debug toolbar | Start, stop, step over/into/out, continue buttons |
| 5.4 | Call stack | Call stack panel |
| 5.5 | Variables | Local/watch variables panel with tree view |
| 5.6 | Debug console | REPL-style expression evaluation |
| 5.7 | Launch config | `launch.json`-style configuration |
| 5.8 | .NET debugger | Integration with `netcoredbg` or `vsdbg` |

**Deliverable:** Set breakpoints, launch .NET apps, inspect variables, step through code.

---

### Phase 6 — Git & Source Control (Weeks 35–38)

**Objective:** Provide integrated Git support.

| # | Task | Details |
| --- | ------ | --------- |
| 6.1 | Git status | Show modified/added/deleted indicators in file explorer |
| 6.2 | Diff view | Side-by-side or inline diff viewer |
| 6.3 | Stage/unstage | Stage individual files or hunks |
| 6.4 | Commit | Commit message editor, commit action |
| 6.5 | Branch management | Create, switch, merge branches |
| 6.6 | Git log | Commit history viewer |
| 6.7 | Blame annotations | Inline blame in editor gutter |

**Deliverable:** Basic Git workflow (status, diff, stage, commit, branch) without leaving IDE.

---

### Phase 7 — NuGet & Package Management (Weeks 39–40)

**Objective:** Manage NuGet packages from within the IDE.

| # | Task | Details |
| --- | ------ | --------- |
| 7.1 | Package search | Search NuGet.org, browse results |
| 7.2 | Install/update/remove | Modify `.csproj` PackageReference |
| 7.3 | Restore | Run `dotnet restore` |
| 7.4 | Installed packages | List installed packages for a project |

**Deliverable:** NuGet panel for searching, installing, and managing packages.

---

### Phase 8 — Panel System & UX Polish (Weeks 41–44)

**Objective:** Implement dockable/splittable panels and refine the UX.

| # | Task | Details |
| --- | ------ | --------- |
| 8.1 | Split editor | Vertical/horizontal editor splits (build on MewUI `SplitPanel`) |
| 8.2 | Docking system | Dock side panels (explorer, output, terminal) to edges — *currently `SplitPanel`-based resizable regions;* revisit `Aprillz.MewUI.MewDock` (VS-style floating/tabbed docking) once its 0.18.1 tool-pane content-rendering issue is resolved |
| 8.3 | Panel resize | Draggable splitters between panels (MewUI `SplitPanel`) |
| 8.4 | Minimap | Editor minimap (scaled-down document preview) |
| 8.5 | Breadcrumbs | File path / symbol breadcrumb bar |
| 8.6 | Notifications | Toast notification system |
| 8.7 | Welcome tab | Getting-started tab on first launch |
| 8.8 | Keyboard shortcuts | Comprehensive keybinding system, customizable |

**Deliverable:** Polished, professional IDE layout with flexible panel arrangement.

---

### Phase 9 — Extension System (Weeks 45–50)

**Objective:** Enable third-party extensions.

| # | Task | Details |
| --- | ------ | --------- |
| 9.1 | Extension manifest | JSON manifest for extensions (name, version, activation) |
| 9.2 | Extension host | Load extensions from disk, sandbox via `AssemblyLoadContext` |
| 9.3 | Extension API | Public API surface for extensions (commands, menus, panels) |
| 9.4 | Language extensions | Register language support (syntax, LSP server path) |
| 9.5 | Theme extensions | Register custom themes/accent colors |
| 9.6 | Tool window extensions | Register custom tool windows |
| 9.7 | Extension manager UI | Browse, install, enable/disable extensions |

**Deliverable:** Functional extension system; sample extensions for Python, Markdown.

---

### Phase 10 — Packaging & Distribution (Weeks 51–52+)

**Objective:** Ship self-contained binaries.

| # | Task | Details |
| --- | ------ | --------- |
| 10.1 | NativeAOT publish | Single-file, trimmed, AOT-compiled for each platform |
| 10.2 | Windows installer | MSI or MSIX package |
| 10.3 | Linux packaging | AppImage, `.deb`, `.rpm` |
| 10.4 | macOS packaging | `.app` bundle (when MewUI macOS support is ready) |
| 10.5 | Auto-update | Check for updates, download, apply |
| 10.6 | Telemetry (opt-in) | Anonymous crash reports, usage statistics |

**Deliverable:** Downloadable installers for Windows and Linux.

---

## 6. Custom Controls Needed

MewUI provides basic controls plus (as of 0.18.x) `SplitPanel` and the `MewDock`
docking extension, but an IDE still requires several custom controls built on
top of `Control` / `FrameworkElement`:

| Custom Control | Base | Description |
| ---------------- | ------ | ------------- |
| `CodeEditor` | `Control` | High-performance text editor with syntax highlighting |
| `EditorGutter` | `Control` | Line numbers, breakpoint dots, fold triangles |
| `EditorMinimap` | `Control` | Scaled document preview |
| `TerminalView` | `Control` | Character grid terminal emulator |
| `DiffViewer` | `Control` | Side-by-side or unified diff view |
| `CompletionPopup` | `Control` | Auto-completion dropdown list |
| `HoverTooltip` | `Control` | Rich hover tooltip with markdown rendering |
| `FileTreeView` | `TreeView` | File-system-aware tree view with icons |
| `BreadcrumbBar` | `Control` | Path/symbol breadcrumb navigation |
| `CommandPalette` | `Control` | Fuzzy-search command palette overlay |

### Now Provided by MewUI (no longer custom)

| Need | Use Instead |
| ------ | ------------- |
| Resizable panel splitter | MewUI `SplitPanel` ✅ *(in use: Solution Explorer / editor / Output layout)* |
| IDE docking container (tool windows, tabs, splits) | `SplitPanel` today; `Aprillz.MewUI.MewDock` once its 0.18.1 tool-pane content-rendering issue is resolved |
| File-type / tool icons | `Aprillz.MewUI.Svg` extension |
| Charts (diagnostics/profiling) | `Aprillz.MewUI.MewCharts` extension |

---

## 7. Key Technical Challenges

| Challenge | Approach |
| ----------- | ---------- |
| **Large file editing** | Piece-table buffer, virtual (viewport-only) rendering, async line indexing |
| **Syntax highlighting perf** | Incremental tokenization, background thread tokenizer, viewport-first |
| **Cross-platform text rendering** | Use MewUI's `IGraphicsContext.DrawText` + custom glyph measurement |
| **Terminal emulation** | VT100/xterm parser, ConPTY (Win) / forkpty (Linux), character cell grid |
| **LSP/DAP integration** | JSON-RPC over stdio, async message pump on background thread |
| **NativeAOT compatibility** | Avoid reflection, use source generators, `System.Text.Json` source-gen |
| **Extension isolation** | `AssemblyLoadContext` per extension, defined API surface |
| **IME support** | Platform-specific IME composition window positioning |
| **DPI awareness** | MewUI handles DPI scaling; ensure all custom controls use `DpiScale` |

---

## 8. Dependencies (NuGet Packages)

| Package | Purpose | AOT-Safe |
| --------- | --------- | ---------- |
| `Aprillz.MewUI` | UI framework (metapackage; v0.18.1) | ✅ |
| `Aprillz.MewUI.MewDock` | VS-style docking for tool windows (Phase 8; deferred — see §3.5 note, using `SplitPanel` for now) | ✅ |
| `Aprillz.MewUI.Svg` | SVG rendering for file/tool icons (Phase 3) | ✅ |
| `Aprillz.MewUI.MewCharts` | Charts for diagnostics/profiling (optional) | ✅ |
| `System.Text.Json` | JSON serialization (settings, LSP, DAP) | ✅ (source-gen) |
| `System.IO.Pipelines` | Efficient stream processing for LSP/DAP | ✅ |
| `Microsoft.Extensions.Logging.Abstractions` | Logging | ✅ |
| `LibGit2Sharp` | Git operations | ⚠️ (native deps) |
| `NuGet.Protocol` | NuGet API client | ⚠️ (evaluate AOT) |
| `TextMateSharp` | TextMate grammar parsing | ⚠️ (evaluate AOT) |

For AOT-unsafe dependencies, consider CLI wrappers (`git`, `dotnet nuget`) as fallbacks.

---

## 9. Non-Goals (Explicit Exclusions)

To keep scope manageable, the following are **not** in scope for v1.0:

- Web/cloud-based IDE
- XAML designer
- WinForms/WPF designer
- Visual Studio-level refactoring engine
- Built-in AI assistant (may add later as extension)
- Mobile development tools
- Database management tools
- Full Visual Studio compatibility (project types, extensions)
- Notebook / REPL interface (may add later)

---

## 10. Success Criteria for v1.0

- [ ] Opens folders and `.sln`/`.csproj` solutions
- [ ] Edits C# files with syntax highlighting and auto-completion
- [ ] Builds .NET projects and shows errors
- [ ] Supports debugging with breakpoints, stepping, variable inspection
- [ ] Integrated terminal
- [ ] Basic Git workflow (status, diff, commit)
- [ ] Runs cross-platform (Windows + Linux)
- [ ] Ships as single NativeAOT binary under 50 MB
- [ ] Starts in under 1 second on modern hardware
- [ ] Extension system with at least 2 sample extensions

---

## 11. Milestones

| Milestone | Target | Phases |
| ----------- | -------- | -------- |
| **M1 — Shell** | Week 4 | Phase 0 |
| **M2 — Editor** | Week 12 | Phase 1 |
| **M3 — Intelligence** | Week 18 | Phase 2 |
| **M4 — Projects** | Week 24 | Phase 3 |
| **M5 — Terminal** | Week 28 | Phase 4 |
| **M6 — Debugging** | Week 34 | Phase 5 |
| **M7 — Git** | Week 38 | Phase 6 |
| **M8 — Polish** | Week 44 | Phase 7 + 8 |
| **M9 — Extensions** | Week 50 | Phase 9 |
| **v1.0 Release** | Week 52+ | Phase 10 |

---

## 12. Risk Register

| Risk | Impact | Likelihood | Mitigation |
| ------ | -------- | ------------ | ------------ |
| MewUI lacks needed control | High | Medium | Build custom controls; leverage `MewDock`/`SplitPanel`/`Svg` extensions; contribute upstream |
| MewUI is pre-1.0 (APIs may break) | Medium | High | Pin exact versions; isolate MewUI usage behind Shell/Editor abstractions; budget for migration each bump (cf. 0.10→0.18) |
| MewUI Linux/macOS host maturity | High | Medium | All three hosts now implemented; prioritize Windows, test Linux/macOS early; contribute fixes |
| NativeAOT breaks dependencies | Medium | Medium | Audit early; use CLI wrappers as fallback |
| Performance with large files | High | Medium | Piece-table, virtual scroll, profiling from day 1 |
| LSP/DAP protocol complexity | Medium | Low | Use existing .NET LSP libraries, test with OmniSharp |
| Single developer capacity | High | High | Phased delivery; MVP-first approach; accept v1.0 limitations |

---

*This document is a living plan. Update it as the project evolves.*
