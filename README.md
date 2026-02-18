# LibraStudio

> **Early Stage Notice:** LibraStudio is currently in a very early stage of development.

LibraStudio is a cross-platform, native .NET IDE built with [Aprillz.MewUI](https://github.com/aprillz/MewUI).

It is designed for developers who want a fast, lightweight desktop IDE experience without Electron or web-based runtime overhead.

LibraStudio is developed as an open-source project with an open-core direction.

## Why LibraStudio

- Native desktop architecture with a focus on startup speed and low memory usage
- Cross-platform direction (Windows first, Linux support in progress)
- Modern IDE roadmap: editing, language intelligence, debugging, terminal, Git, NuGet, and extensions
- Built with a NativeAOT-friendly technology stack

## What’s Available Today

LibraStudio is in early development, and currently includes:

- Main shell UI (menu bar, status bar, sidebar placeholder, editor workspace)
- Multi-tab document editing flow
- Basic file actions (New, Open, Save, Save As, Close)
- Tab lifecycle actions (Save All, Close Others, Close All)
- Unsaved-changes confirmation on close

## What’s Next

Upcoming milestones include:

- High-performance custom editor core (piece table / rope-based buffer)
- LSP and DAP integration
- Integrated terminal
- Git and NuGet workflows
- Extension system

For detailed phase-by-phase planning, see [WORKPLAN.md](WORKPLAN.md).

## Project Documents

- [WORKPLAN.md](WORKPLAN.md): long-term roadmap, phases, and implementation priorities
- [PROGRESS.md](PROGRESS.md): current progress snapshot and completed items

## Open Source & Open Core

LibraStudio is and will remain open source at its core.

The project direction is open core: core IDE capabilities are built in public, while some advanced or ecosystem-level features may evolve through separate offerings over time.

This approach is intended to keep the foundation transparent and community-driven while making long-term development sustainable.

## Acknowledgments

This project began as a direct inspiration from the development of [Aprillz/MewUI](https://github.com/aprillz/MewUI).

Special thanks to **aprillz** for creating and maintaining MewUI.

LibraStudio aims to grow alongside the MewUI ecosystem as a collaborative, mutually supportive project.

## Quick Start

Requirements:

- .NET SDK 10.0 or newer
- Windows or Linux

From the repository root:

```bash
dotnet build
dotnet run --project src/LibraStudio
```

## License

LibraStudio is licensed under the GNU Affero General Public License v3.0 or later.

See [LICENSE](LICENSE) for full text.
