# 6. Desktop app in its own window (Photino) while keeping the local Blazor Server

- Status: Accepted (supersedes in part [ADR-0005](0005-desktop-host-blazor-server-on-loopback.md))
- Date: 2026-11-26

Recorded retroactively on 2026-11-30 from the design spec [`2026-11-26-escritorio-ventana-propia-design.md`](../design/2026-11-26-escritorio-ventana-propia-design.md).

## Context and Problem Statement

The first desktop version was an executable with a console window that opened the app in the browser. It worked but looked like a development tool. The goal was a real desktop app: its own window and icon, no console, an installer on Windows, an AppImage on Linux, free distribution through GitHub Releases and a notice when a new version exists.

## Considered Options

- **Photino window pointing at the existing local server** (chosen): WebView2 on Windows, WebKitGTK on Linux; Blazor keeps running on the loopback Kestrel server.
- **Photino.Blazor in-process, without an HTTP server:** same model as the Android app, but `/_vault/` with range requests would have to be rewritten as a custom scheme and the PDF viewer and maps validated again in that WebView; more risk for the same result for the user.
- **MAUI for Windows:** Windows only, and MSIX packaging requires signing.
- **Electron:** would ship all of Chromium (over 100 MB) and add Node to the stack with no benefit for this app.

## Decision Outcome

Chosen option: **a Photino window over the existing loopback server**. `DmCompanion.Desktop` becomes a `WinExe` on Windows; the host starts with `StartAsync()`, creates the window when Kestrel is listening, and stops the host on close (which flushes the pending map). Window size and position are remembered. Everything that was already decided in ADR-0005 about loopback, `Host` filtering, the log folder, a single instance and saving on close stays.

### Consequences

- Good: minimal change to the code that already worked; the screens and `/_vault/` with ranges for pdf.js are untouched.
- Good: no certificate is bought: the installer and executable are not signed, so SmartScreen warns the first time (a non-goal in the spec); there is no auto-update, only a notice with a link.
- Bad: a local HTTP server still runs behind the window, so the loopback guard and `Host` filter must stay.
- Bad: the app depends on WebView2 (Windows) and WebKitGTK (Linux) being installed.
