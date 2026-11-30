# 3. .NET MAUI Blazor Hybrid with a Konva.js canvas for the map

- Status: Accepted
- Date: 2026-11-03

Recorded retroactively on 2026-11-30 from the design spec [`2026-11-03-dm-companion-design.md`](../design/2026-11-03-dm-companion-design.md) (section 3), with the state-ownership rule from [`2026-11-12-fase-2-mapa-design.md`](../design/2026-11-12-fase-2-mapa-design.md) (section 6.3).

## Context and Problem Statement

The target is an Android tablet app that works on a folder of files, with a map that needs grid, fog, drawing with a stylus and tokens. The author's usual stack is C#. Which UI technology is used?

## Considered Options

- **.NET MAUI + Blazor Hybrid, with Konva.js for the map** (chosen).
- **PWA (React/TS):** rejected because Chrome on Android cannot open an arbitrary folder (`showDirectoryPicker`), which is needed to work on the synced vault.
- **Flutter / Kotlin:** better native integration, but outside the usual stack (C#) with no learning goal to justify it.
- **SkiaSharp for the map:** faster, but gestures, hit-testing and layers would have to be written by hand.

## Decision Outcome

Chosen option: **MAUI Blazor Hybrid** with the map drawn by **Konva.js** (bundled in `wwwroot`, never loaded from a CDN, so it works offline). The same approach later applies to pdf.js for the manual viewer. C# <-> JS interop goes through one service per feature and is limited to "state to JS" and "events from JS".

For the map state, the spec compared two approaches and chose **C# as the source of truth, with JS only painting**: operations (move, add, delete, undo) are tested in `Core`; during a drag or stroke JS paints locally and sends one event when it ends. The alternative (state living in JS, C# only storing the JSON) means less interop but leaves the logic untested in `Core`.

### Consequences

- Good: the stack stays in C# for everything except the canvas; Razor components can be unit-tested with bUnit.
- Good: the same Razor screens can be hosted outside MAUI (see [ADR-0004](0004-thin-maui-shell-shared-screens.md)).
- Bad: a JavaScript layer (Konva, pdf.js) to maintain, tested separately with `node --test`.
- Bad: every map change crosses the C#/JS bridge; accepted because it happens on release, not on every frame.
- Bad: Android-only at first; other platforms needed their own hosts (ADR-0005, ADR-0006).
