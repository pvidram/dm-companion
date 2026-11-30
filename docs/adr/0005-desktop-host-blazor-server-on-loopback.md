# 5. Desktop host: Blazor Server on loopback, opened in the browser

- Status: Superseded in part by [ADR-0006](0006-desktop-native-window-with-photino.md) (the server and the loopback security stay; opening the app in the browser and the console are replaced)
- Date: 2026-11-13

Recorded retroactively on 2026-11-30 from the design spec [`2026-11-13-version-pc-design.md`](../design/2026-11-13-version-pc-design.md).

## Context and Problem Statement

A friend of the author was going to test the app on a Windows PC, not on a tablet. The app only built for Android, and on a PC only the development-only DevHost existed. How is the app delivered on a PC?

## Considered Options

- **A desktop host reusing the shared screens:** a self-contained Windows executable that starts a local Blazor Server app and opens it in the default browser (chosen).
- **A native MAUI build for Windows (`net10.0-windows`):** left for when usage justifies it (listed as a non-goal in the spec).

## Decision Outcome

Chosen option: **`DmCompanion.Desktop`**, a Blazor Web App (Interactive Server) with the same service wiring as the DevHost but with its own platform implementations. It listens on loopback only (aborts if any address is not loopback), accepts only `localhost` / `127.0.0.1` as `Host` (protection against DNS rebinding), keeps antiforgery on, and allows a single instance. It can be built from WSL (`dotnet publish -r win-x64` needs no Windows).

### Consequences

- Good: no new UI; the friend got a zip with an executable and a short guide.
- Good: local-only by default, so the PC version is not exposed on the network.
- Bad: it looked like a development tool: a console window had to stay open and the app opened in a browser tab. This is what [ADR-0006](0006-desktop-native-window-with-photino.md) addressed.
