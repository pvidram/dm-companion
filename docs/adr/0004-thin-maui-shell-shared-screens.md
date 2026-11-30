# 4. MAUI project as thin platform glue; screens in a shared Razor class library

- Status: Accepted
- Date: 2026-11-03

Recorded retroactively on 2026-11-30 from the design spec [`2026-11-03-dm-companion-design.md`](../design/2026-11-03-dm-companion-design.md) (section 3.1, principles). The `Screens` library itself first appears in the specs of the following phases (for example [`2026-11-12-fase-2-mapa-design.md`](../design/2026-11-12-fase-2-mapa-design.md)) and is the basis of [`2026-11-13-version-pc-design.md`](../design/2026-11-13-version-pc-design.md).

## Context and Problem Statement

The MAUI Android project is the slowest to build and test and needs a device or emulator. Where do the logic and the screens live so that most of the app can be developed and tested without it?

## Considered Options

- **Everything in the App project.** This was the initial layout sketched in the spec (Razor `Components/` and the canvas inside `DmCompanion.App`).
- **Logic in `Core`, screens in a shared Razor class library (`DmCompanion.Screens`), and the App as shell plus platform bridge** (chosen). Screens reference only Core and `DmCompanion.UI` (the design system); the platform (storage, audio, TV, share inbox) sits behind interfaces in `Screens/Platform`, and each host registers its implementations.

## Decision Outcome

Chosen option: **thin App, shared `Screens`**. The same screens are hosted by the Android app (`DmCompanion.App`), a Blazor Server DevHost for the browser during development, and the desktop app (`DmCompanion.Desktop`).

### Consequences

- Good: `Core` and `Screens` run and are tested (xUnit, bUnit) on Linux in CI without the Android workload; the DevHost is a fast feedback loop.
- Good: the desktop version reuses the screens instead of being a second UI (it is a host, not a rewrite).
- Bad: platform differences need an interface plus one implementation per host; optional services are requested with `GetService` (for example `IUpdateCheck`, registered only by the desktop host).
- Bad: the Android app itself is not covered by CI and is checked manually on a tablet.
