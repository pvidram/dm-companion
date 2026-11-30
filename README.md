# DM Companion

[English](README.md) · [Español](README.es.md)

An offline Android tablet app (plus a desktop app for Windows and Linux) that helps a Dungeon Master run **D&D 5e (2024)** sessions: campaign notes, a map with tokens, combat and initiative, an offline rules glossary, ambient sound and a players' view on a TV.

<!-- SCREENSHOT docs/screenshots/hero-map-combat.png
     Show: full-screen map on a tablet in landscape, mid-combat: PC and enemy tokens, the turn strip at the top, one token with reduced HP.
     Then replace this comment with: ![DM Companion mid-combat on a tablet: map with tokens, turn strip and a wounded enemy](docs/screenshots/hero-map-combat.png) -->

<!-- SCREENSHOT docs/screenshots/demo.gif (optional)
     Show: a 10-15 second GIF of moving a token with the stylus and passing the turn.
     Then replace this comment with: ![Moving a token with the stylus and passing the turn](docs/screenshots/demo.gif) -->

<!-- Screenshots: PNG, 1600 px wide, taken with `samples/vault-demo` only (never a real campaign vault) -->

## Why

I run my games from a tablet at the table and keep my campaign in an [Obsidian](https://obsidian.md) vault. I wanted one app that reads that vault directly and covers what I actually use during a session, without the weight of a VTT:

- **Offline first.** No accounts, no cloud, no telemetry. The app works on a folder of Markdown files.
- **The vault is the database.** Notes, characters and maps live as plain files (Markdown + YAML frontmatter, JSON sidecar state next to each map), so Obsidian and the app can both edit them.
- **Sync is not the app's job.** The vault is kept in sync between the PC and the tablet by [Syncthing](https://syncthing.net); the app only detects and surfaces sync conflicts.
- **Built for a tablet and a stylus**: big touch targets, pen gestures, low-light friendly theme.

## Features

- **Vault of notes:** Obsidian-style Markdown with YAML frontmatter, wiki links, character sheets, creature notes, broken-link and sync-conflict handling.

<!-- SCREENSHOT docs/screenshots/vault-note.png
     Show: the note of a character from the demo vault (for example Captain Ysolde) with the frontmatter rendered and wiki links.
     Then replace this comment with: ![A character note from the demo vault with rendered frontmatter and wiki links](docs/screenshots/vault-note.png) -->

- **Map with tokens:** Konva-based canvas, grid, drawing and measuring, undo/redo, tokens for PCs, allies and enemies, current HP on tokens.
- **Game systems:** pluggable systems (D&D 5e, a generic one and a Cosmere preview) that define stats, HP rules and combat rules.
- **Combat and initiative:** turn strip, rounds, damage and healing, conditions with durations, death saves, combat log.

<!-- SCREENSHOT docs/screenshots/combat.png
     Show: the combat panel with initiative order, conditions with durations and the log.
     Then replace this comment with: ![Combat panel with initiative, conditions with durations and the combat log](docs/screenshots/combat.png) -->

- **Fog of war and players' view:** fog zones (reveal, trace, erase), total fog or NPC-only fog, freehand drawing, opaque on the TV and translucent for the DM.
- **Grid calibration:** calibrate the map grid by drawing a rectangle over a known number of cells.
- **Second screen on a TV:** a small local HTTP/SSE server with a user-chosen code; in combat the TV map takes all the space below the initiative strip; the TV shows a players-safe view (hidden tokens, aliases, enemy health by state, fixed framing), character sheets, images, glossary entries and manual pages.

<!-- SCREENSHOT docs/screenshots/tv-players-view.png
     Show: the players' view on the TV with fog of war; better still, next to the DM view of the same map.
     Then replace this comment with: ![Players' view on a TV with fog of war, next to the DM view of the same map](docs/screenshots/tv-players-view.png) -->

- **Glossary (SRD 5.2.1 in Spanish):** rules, conditions, creatures, spells, magic items, equipment and character options, searchable in Spanish or English, copy an entry to the vault, add a creature to the map.

<!-- SCREENSHOT docs/screenshots/glossary.png
     Show: glossary search with a creature entry open.
     Then replace this comment with: ![Glossary search with a creature entry open](docs/screenshots/glossary.png) -->

- **PDF manuals:** pdf.js viewer with range loading, continuous reading (scroll through the pages), zoom, outline, text search, bookmarks stored next to the PDF, "show on TV" for a page or a cropped area.

<!-- SCREENSHOT docs/screenshots/pdf-manual.png
     Show: the viewer with the outline and a page.
     Then replace this comment with: ![PDF manual viewer with the outline and a page](docs/screenshots/pdf-manual.png) -->

- **Players' journal:** entries with images for each character, received from Android's "Share" menu, links to glossary creatures, a generated shared logbook and a slideshow on the TV.

<!-- SCREENSHOT docs/screenshots/journal.png
     Show: a character's journal with an entry and its images, next to the shared logbook.
     Then replace this comment with: ![Players' journal with an entry, its images and the shared logbook](docs/screenshots/journal.png) -->

- **Resizable panels and floating windows:** drag the panel dividers to resize them, or detach a panel into a floating window and pin it with a pushpin.
- **Add a player from the app:** create a new character without leaving the app.
- **Create a vault from the app:** start a new vault and add folders to it from the app.
- **Ambient sound:** background tracks and sound effects with per-effect volume and repeat mode, fades, scenes, a field in note frontmatter to start a scene.

<!-- SCREENSHOT docs/screenshots/ambient-sound.png
     Show: the scenes and effects panel.
     Then replace this comment with: ![Ambient sound panel with scenes and effects](docs/screenshots/ambient-sound.png) -->

- **Desktop app:** the same screens in a native window on Windows and Linux.

The UI language of the app and the bundled rules content is Spanish.

## Download

Get the latest release from <https://github.com/pvidram/dm-companion/releases/latest>.

- **Windows:** run the installer (`dm-companion-<version>-win-x64-setup.exe`; per-user, no admin rights needed) or unzip the portable `dm-companion-<version>-win-x64.zip` and run `DMCompanion.exe`. The app is not signed, so the first time SmartScreen warns you: "More info → Run anyway". It needs the Microsoft Edge WebView2 Runtime, which Windows 11 and an updated Windows 10 already have; if it is missing, the app shows a dialog with the download link.
- **Linux:** download `dm-companion-<version>-x86_64.AppImage`, then `chmod +x dm-companion-*.AppImage` and run it. It needs WebKitGTK and libnotify: `sudo apt install libwebkit2gtk-4.1-0 libnotify4` on Debian/Ubuntu, `sudo dnf install webkit2gtk4.1 libnotify` on Fedora.
- **Android (tablet, Android 11 or later):** download `dm-companion-<version>-android.apk` and open it on the tablet (allow installing from that source when asked). Later releases install over it as updates. A copy installed from a local debug build has a different signature: uninstall it first; the vault lives outside the app, so notes are kept, but app preferences are not.

The app opens in its own window (no console, no browser), remembers its size and position, and saves the map when you close it. At startup it checks whether there is a newer version (an anonymous request to the GitHub API, sending only a generic User-Agent) and shows a banner with a link to download it. You can turn the check off with "Buscar versiones nuevas al arrancar" on the vault diagnostics screen.

## Architecture

The solution (`DmCompanion.slnx`) separates rules and domain logic from presentation and from the platform, so almost everything runs and is tested without a device:

| Project | What it is |
|---|---|
| `src/DmCompanion.Core` | Pure .NET domain logic: vault model, maps, game systems, combat, audio scenes, glossary and manuals models, TV state. No UI or I/O dependencies. |
| `src/DmCompanion.Infrastructure` | File-system access to the vault and the file watcher. |
| `src/DmCompanion.UI` | Design system: CSS tokens and Razor components (with a `/styleguide` page). |
| `src/DmCompanion.Screens` | Razor screens and JS interop shared by every host. |
| `src/DmCompanion.App` | .NET MAUI Android app (Blazor Hybrid): only the shell and the platform bridge (audio, files, TV server). |
| `src/DmCompanion.DevHost` | Blazor host to run the screens in a browser during development. |
| `src/DmCompanion.Desktop` | Desktop app for Windows and Linux: Blazor Server on loopback shown in a native window (Photino), packaged as an installer, a portable zip and an AppImage. |
| `tools/DmCompanion.SrdImport` | Tool that turns the compendio-srd data into the glossary JSON packs. |
| `tests/*` | xUnit test projects for each of the above, plus JS tests in `tests/js`. |
| `samples/vault-demo` | Demo vault used by tests and manual checks. |

Why this split: the MAUI project is the slowest to build and the hardest to test, so it holds nothing but platform glue. All screens live in a Razor class library that three hosts (Android, browser, desktop) reuse, which makes the browser DevHost a fast feedback loop and lets the desktop version come almost for free.

Key decisions and their rationale: [`docs/adr/`](docs/adr/).

## Stack

- .NET 10, .NET MAUI and Blazor Hybrid (`net10.0-android`, Android 11 or later), Blazor Server for the DevHost and desktop hosts (the desktop one inside a Photino window).
- Konva.js for the map, pdf.js for manuals, YamlDotNet and Markdig for vault content.
- xUnit, AwesomeAssertions and bUnit for tests; `node --test` for the JS modules.

## Testing

```bash
dotnet test tests/DmCompanion.Core.Tests
dotnet test tests/DmCompanion.Infrastructure.Tests
dotnet test tests/DmCompanion.UI.Tests
dotnet test tests/DmCompanion.Screens.Tests        # bUnit component and session tests
dotnet test tests/DmCompanion.DevHost.Tests
dotnet test tests/DmCompanion.Desktop.Tests
dotnet test tests/DmCompanion.SrdImport.Tests
node --test tests/js/*.test.js                     # JS geometry, gestures, audio, TV layout
```

The CI (`.github/workflows/ci.yml`) builds and tests everything on Linux, and builds the MAUI app for Android in a separate job. The Android app itself is checked manually on a tablet.

## Build and run

Requirements: the .NET SDK from `global.json`. The Android build also needs the `maui-android` workload, a JDK and the Android SDK.

```bash
# Screens in the browser (DevHost): http://localhost:5180
dotnet watch --project src/DmCompanion.DevHost

# Desktop app (native window)
dotnet run --project src/DmCompanion.Desktop
scripts/publish-desktop.sh <win-x64|linux-x64> <version>   # dist/ (zip or AppImage)
# .github/workflows/release.yml: pushing a v* tag builds the installer, zip, AppImage and signed APK and drafts a GitHub release

# Android (tablet connected through adb)
dotnet workload install maui-android
dotnet build src/DmCompanion.App -f net10.0-android -t:Run
```

The DevHost works on a copy of `samples/vault-demo`. See [README.es.md](README.es.md) for the full setup, wireless `adb` pairing and APK release steps (in Spanish).

## Roadmap

Everything planned is done: vault and screens (1), map with tokens and game systems (2), combat (3), fog of war and players' view (4), SRD glossary (5), PDF manuals (5b) with continuous reading (5c), ambient sound (6), TV second screen (7), players' journal (8), desktop version, resizable panels, adding a player, creating a vault, fog by type and freehand drawing, grid calibration and the maximised TV map. Nothing is currently planned. Design docs, in Spanish, are in [`docs/design/`](docs/design/).

## About this repository

DM Companion was developed in a private repository. This public version has its history condensed into one commit per phase, and it includes the agent instructions (`CLAUDE.md` and `.claude/rules/`), because they show how AI-assisted work is done in the project. Handoffs and manual checklists were left out. Design specs, in Spanish, are kept in [`docs/design/`](docs/design/). The way of working is described in [CONTRIBUTING.md](CONTRIBUTING.md), and the key architecture decisions are in [`docs/adr/`](docs/adr/).

## License

Code: [MIT](LICENSE). The SRD 5.2.1 content in `src/DmCompanion.Core/Glossary/Packs/` is **not** MIT: it is CC-BY-4.0, modified (third-party Spanish translation via compendio-srd, reformatted to JSON). Third-party components and attributions: [NOTICE.md](NOTICE.md).

Not affiliated with, endorsed or sponsored by Wizards of the Coast. Dungeons & Dragons and D&D are trademarks of Wizards of the Coast.
