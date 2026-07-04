# LibraStudio — Progress Tracker

> Auto-generated from [WORKPLAN.md](WORKPLAN.md) — Check off tasks as they are completed.
>
> **Last Updated:** 2026-07-05

---

## Summary

| Phase | Description | Progress |
| ----- | ----------- | -------- |
| Phase 0 | Foundation | 🟡 3 / 7 |
| Phase 1 | Code Editor Core | 🔲 0 / 12 |
| Phase 2 | Syntax Highlighting & Language Support | 🔲 0 / 12 |
| Phase 3 | File Explorer & Project System | 🟡 3 / 10 |
| Phase 4 | Integrated Terminal | 🔲 0 / 6 |
| Phase 5 | Debugging | 🔲 0 / 8 |
| Phase 6 | Git & Source Control | 🔲 0 / 7 |
| Phase 7 | NuGet & Package Management | 🔲 0 / 4 |
| Phase 8 | Panel System & UX Polish | 🟡 1 / 8 |
| Phase 9 | Extension System | 🔲 0 / 7 |
| Phase 10 | Packaging & Distribution | 🔲 0 / 6 |
| **Total** | | **7 / 87** |

---

## Milestones

| Milestone | Target | Status |
| --------- | ------ | ------ |
| M1 — Shell | Week 4 | � In Progress |
| M2 — Editor | Week 12 | 🔲 Not Started |
| M3 — Intelligence | Week 18 | 🔲 Not Started |
| M4 — Projects | Week 24 | 🟡 In Progress |
| M5 — Terminal | Week 28 | 🔲 Not Started |
| M6 — Debugging | Week 34 | 🔲 Not Started |
| M7 — Git | Week 38 | 🔲 Not Started |
| M8 — Polish | Week 44 | 🔲 Not Started |
| M9 — Extensions | Week 50 | 🔲 Not Started |
| v1.0 Release | Week 52+ | 🔲 Not Started |

---

## Phase 0 — Foundation (Weeks 1–4)

**Objective:** Establish the project skeleton, build infrastructure, and verify MewUI integration.

- [x] **0.1** Project scaffolding — Create solution, projects, directory structure
- [ ] **0.2** CI/CD pipeline — GitHub Actions: build, test, publish for Win/Linux
- [x] **0.3** MewUI integration proof — Minimal app with `Window`, `DockPanel`, `TabControl`, `MenuBar`
- [x] **0.4** Application shell — Main window with top menu, status bar, sidebar, center editor area
- [ ] **0.5** Theme system — Dark/light theme toggle, accent color, persist preference
- [ ] **0.6** Settings infrastructure — JSON-based settings (user + workspace), keybindings
- [ ] **0.7** Command system — Command palette, keybinding dispatch, ICommand abstraction

**Deliverable:** Application launches, shows themed shell with placeholder panels.

---

## Phase 1 — Code Editor Core (Weeks 5–12)

**Objective:** Build a high-performance text editor control on top of MewUI.

- [ ] **1.1** Text buffer — Piece-table or rope data structure for O(log n) edits
- [ ] **1.2** Custom editor control — Subclass MewUI `Control`; own Measure/Arrange/Render cycle
- [ ] **1.3** Text rendering — Character-level layout with font metrics via `IGraphicsContext`
- [ ] **1.4** Scrolling — Virtual scrolling (render only visible lines), smooth scroll
- [ ] **1.5** Caret & selection — Single and multi-cursor support, block selection
- [ ] **1.6** Keyboard input — Character input, shortcuts, IME support
- [ ] **1.7** Line numbers gutter — Gutter panel with line numbers, current-line highlight
- [ ] **1.8** Undo/redo — Operation-based undo stack with grouping
- [ ] **1.9** Word wrap — Optional soft-wrap mode
- [ ] **1.10** Large file support — Memory-mapped file loading, lazy line indexing
- [ ] **1.11** Copy/cut/paste — Clipboard integration via `IClipboardService`
- [ ] **1.12** Find & replace — In-file search with regex, highlights, replace all

**Deliverable:** Full-featured code editor control that can open, edit, and save files.

---

## Phase 2 — Syntax Highlighting & Language Support (Weeks 13–18)

**Objective:** Add syntax coloring including an LSP client for language intelligence.

- [ ] **2.1** Token model — Token types (keyword, string, comment, etc.) with spans
- [ ] **2.2** TextMate grammar — Parse `.tmLanguage` / `.tmGrammar` files for tokenization
- [ ] **2.3** Incremental tokenizer — Re-tokenize only changed lines
- [ ] **2.4** Theme tokens — Map token types to theme colors
- [ ] **2.5** LSP client — JSON-RPC over stdio/pipe; `initialize`, `textDocument/*`
- [ ] **2.6** Diagnostics — Squiggly underlines, error/warning markers in gutter
- [ ] **2.7** Auto-completion — Completion popup (use `ContextMenu`-style overlay)
- [ ] **2.8** Hover info — Tooltip on hover with type/doc info
- [ ] **2.9** Go to definition — Navigate to symbol definition
- [ ] **2.10** Symbol outline — Document symbols sidebar
- [ ] **2.11** Code actions — Quick-fix light-bulb menu
- [ ] **2.12** Signature help — Parameter hint popup

**Deliverable:** C# and JSON syntax highlighting; C# intelligence via OmniSharp/Roslyn LSP.

---

## Phase 3 — File Explorer & Project System (Weeks 19–24)

**Objective:** Build file navigation, solution/project model, and build integration.

- [x] **3.1** File explorer tree — `TreeView`-based Solution Explorer with file-system integration (`SolutionExplorerView`)
- [ ] **3.2** File icons — Map file extensions to icon glyphs or small bitmaps
- [ ] **3.3** File operations — New, rename, delete, move files via context menu
- [x] **3.4** Solution model — Parse `.slnx`/`.csproj` files (`LibraStudio.Project`: `SolutionLoader`, `ProjectLoader`; console vs class-library detection)
- [x] **3.5** Project tree — Solution Explorer with solution → project → folder → file hierarchy; click a file to open it in the editor
- [ ] **3.6** Build integration — Invoke `dotnet build` / `dotnet run`, capture output
- [ ] **3.7** Error list — Parse MSBuild output, show errors in panel
- [ ] **3.8** Output panel — Build output, log output
- [ ] **3.9** File watchers — `FileSystemWatcher` for external changes
- [ ] **3.10** Recent files — MRU list, startup screen

**Deliverable:** Open folders/solutions, browse files, build projects, see errors.

---

## Phase 4 — Integrated Terminal (Weeks 25–28)

**Objective:** Embed a terminal emulator inside the IDE.

- [ ] **4.1** PTY abstraction — Platform-specific pseudo-terminal (ConPTY on Windows, pty on Linux)
- [ ] **4.2** VT100 parser — Parse ANSI/VT escape sequences for rendering
- [ ] **4.3** Terminal control — Custom MewUI control: character grid + scrollback
- [ ] **4.4** Shell integration — Launch default shell (PowerShell, bash, zsh)
- [ ] **4.5** Multiple terminals — Tab-based terminal management
- [ ] **4.6** Copy/paste — Terminal clipboard integration

**Deliverable:** Functional integrated terminal with ANSI color support.

---

## Phase 5 — Debugging (Weeks 29–34)

**Objective:** Integrate Debug Adapter Protocol for .NET debugging.

- [ ] **5.1** DAP client — JSON-based Debug Adapter Protocol client
- [ ] **5.2** Breakpoints — Set/remove breakpoints in gutter, persist across sessions
- [ ] **5.3** Debug toolbar — Start, stop, step over/into/out, continue buttons
- [ ] **5.4** Call stack — Call stack panel
- [ ] **5.5** Variables — Local/watch variables panel with tree view
- [ ] **5.6** Debug console — REPL-style expression evaluation
- [ ] **5.7** Launch config — `launch.json`-style configuration
- [ ] **5.8** .NET debugger — Integration with `netcoredbg` or `vsdbg`

**Deliverable:** Set breakpoints, launch .NET apps, inspect variables, step through code.

---

## Phase 6 — Git & Source Control (Weeks 35–38)

**Objective:** Provide integrated Git support.

- [ ] **6.1** Git status — Show modified/added/deleted indicators in file explorer
- [ ] **6.2** Diff view — Side-by-side or inline diff viewer
- [ ] **6.3** Stage/unstage — Stage individual files or hunks
- [ ] **6.4** Commit — Commit message editor, commit action
- [ ] **6.5** Branch management — Create, switch, merge branches
- [ ] **6.6** Git log — Commit history viewer
- [ ] **6.7** Blame annotations — Inline blame in editor gutter

**Deliverable:** Basic Git workflow (status, diff, stage, commit, branch) without leaving IDE.

---

## Phase 7 — NuGet & Package Management (Weeks 39–40)

**Objective:** Manage NuGet packages from within the IDE.

- [ ] **7.1** Package search — Search NuGet.org, browse results
- [ ] **7.2** Install/update/remove — Modify `.csproj` PackageReference
- [ ] **7.3** Restore — Run `dotnet restore`
- [ ] **7.4** Installed packages — List installed packages for a project

**Deliverable:** NuGet panel for searching, installing, and managing packages.

---

## Phase 8 — Panel System & UX Polish (Weeks 41–44)

**Objective:** Implement dockable/splittable panels and refine the UX.

- [ ] **8.1** Split editor — Vertical/horizontal editor splits
- [ ] **8.2** Docking system — Dock side panels (explorer, output, terminal) to edges *(current: resizable `SplitPanel` regions; see note on MewDock below)*
- [x] **8.3** Panel resize — Draggable splitters between panels (`SplitPanel`: explorer ↔ editor, editor ↔ output)
- [ ] **8.4** Minimap — Editor minimap (scaled-down document preview)
- [ ] **8.5** Breadcrumbs — File path / symbol breadcrumb bar
- [ ] **8.6** Notifications — Toast notification system
- [ ] **8.7** Welcome tab — Getting-started tab on first launch
- [ ] **8.8** Keyboard shortcuts — Comprehensive keybinding system, customizable

**Deliverable:** Polished, professional IDE layout with flexible panel arrangement.

---

## Phase 9 — Extension System (Weeks 45–50)

**Objective:** Enable third-party extensions.

- [ ] **9.1** Extension manifest — JSON manifest for extensions (name, version, activation)
- [ ] **9.2** Extension host — Load extensions from disk, sandbox via `AssemblyLoadContext`
- [ ] **9.3** Extension API — Public API surface for extensions (commands, menus, panels)
- [ ] **9.4** Language extensions — Register language support (syntax, LSP server path)
- [ ] **9.5** Theme extensions — Register custom themes/accent colors
- [ ] **9.6** Tool window extensions — Register custom tool windows
- [ ] **9.7** Extension manager UI — Browse, install, enable/disable extensions

**Deliverable:** Functional extension system; sample extensions for Python, Markdown.

---

## Phase 10 — Packaging & Distribution (Weeks 51–52+)

**Objective:** Ship self-contained binaries.

- [ ] **10.1** NativeAOT publish — Single-file, trimmed, AOT-compiled for each platform
- [ ] **10.2** Windows installer — MSI or MSIX package
- [ ] **10.3** Linux packaging — AppImage, `.deb`, `.rpm`
- [ ] **10.4** macOS packaging — `.app` bundle (when MewUI macOS support is ready)
- [ ] **10.5** Auto-update — Check for updates, download, apply
- [ ] **10.6** Telemetry (opt-in) — Anonymous crash reports, usage statistics

**Deliverable:** Downloadable installers for Windows and Linux.

---

## v1.0 Success Criteria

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

## Notes & Log

> Use this section to record progress notes, blockers, and decisions.

| Date | Note |
| ---- | ---- |
| 2026-02-08 | Progress tracker created from WORKPLAN.md |
| 2026-02-08 | Created LibraStudio.Common, LibraStudio.Editor projects. Built minimal tabbed text editor with MultiLineTextBox — file New/Open/Save/SaveAs/Close via menu & keyboard shortcuts (Ctrl+N/O/S/W, Ctrl+Shift+S). Dirty state tracking with tab header indicator. Status bar with file info. |
| 2026-02-18 | Completed Phase 0.4 application shell layout in `LibraStudio.Shell`: top menu, bottom status bar, left sidebar placeholder, and center editor tab area. Verified with `dotnet build src/LibraStudio.Shell/LibraStudio.Shell.csproj` and `dotnet build src/LibraStudio/LibraStudio.csproj`. |
| 2026-02-18 | Reinforced multi-tab management on top of 0.4: stable untitled tab naming, duplicate-open prevention via normalized path tracking, `Save All`, `Close Others`, `Close All`, and safe exit flow with unsaved-change prompts. Added menu/shortcut integration and re-verified builds for Shell and app projects. |
| 2026-07-05 | **Upgraded Aprillz.MewUI 0.10.6 → 0.18.1** (metapackage). Migrated breaking API changes: (1) startup now explicitly registers a platform host + graphics backend — `Win32Platform.Register()` + `Direct2DBackend.Register()` on Windows, `X11Platform`/`MewVGX11Backend` on Linux — replacing the removed `Application.DefaultGraphicsBackend`/`GraphicsBackend` enum; (2) `MessageBox.Show(...)` → themed managed `MessageBox.AskYesNoCancel(...)`/`Notify(...)` (owner is now a `Window`, not `IntPtr`); (3) `ContextMenu` rebuilt from a `Menu` model. `EditorManager` now takes a `Window` (derives `.Handle` for file dialogs). Verified: full solution builds 0 warnings/0 errors **and** app launches cleanly (window opens, no startup exception). Updated WORKPLAN §2/§3/§6/§8/§12 for the new controls (`ToggleButton`, `NumericUpDown`, `ColorPicker`, `DatePicker`, `Calendar`, `Expander`, `SplitPanel`, …), platform/backend registration model, and MewUI extensions (`MewDock`, `Svg`, `MewCharts`, `Skia`, `WebView2`). |
| 2026-07-05 | **Solution/project loading + Solution Explorer + docking layout (Phase 3.1/3.4/3.5, 8.3).** New **`LibraStudio.Project`** project: `SolutionLoader` parses `.slnx`, `ProjectLoader` parses `.csproj` (infers **Console** from `OutputType` Exe/WinExe vs **Class Library** otherwise, reads TFM, enumerates `.cs` files excl. bin/obj); `ExplorerTreeBuilder` builds a solution→project→folder→file tree. Shell: **`SolutionExplorerView`** (`TreeView`, auto-expands solution + projects, click a file to open), **`OutputView`** (append-only log). MainWindow rebuilt as a Visual-Studio-style layout — Solution Explorer (left) / editor document well (centre) / Output (bottom) — using resizable `SplitPanel` splitters. Added **File → Open Solution/Project…** (Ctrl+Shift+O) and a startup CLI arg (`LibraStudio.exe path.slnx`). Verified **end-to-end via the running GUI**: loaded this repo's `librastudio.slnx` (5 projects, correct Console/Class-Library kinds shown), expanded a project, clicked `FileUtils.cs` → it opened in a new editor tab with real content. Full solution builds 0 warnings/0 errors. |
| 2026-07-05 | **Note — MewDock (`Aprillz.MewUI.MewDock`) evaluated and set aside for now.** Its `DockingManager` docks panes correctly, but in 0.18.1 tool-pane content hosting did not render composite/virtualized controls (a `TreeView` or `StackPanel` of rows showed empty, and mouse-over raised "visual is not connected to a window"); only simple leaf content (a `TextBlock`) rendered. The same `TreeView` renders fine in a normal window/`SplitPanel` visual tree. Both `AddToolPane` and the `ContentFactory`+`LoadLayout` paths (as in the MewDock sample) were tried. Using `SplitPanel`-based resizable docking for now; revisit MewDock on a later MewUI release for true dockable/floating tool windows (Phase 8.2). |

---

*Update the Summary table counts and Milestone statuses as tasks are checked off.*
