# 7. TV second screen served over local HTTP with a server-sent events channel

- Status: Accepted (replaces the Android `Presentation` API mentioned in the global spec)
- Date: 2026-11-15

Recorded retroactively on 2026-11-30 from the design spec [`2026-11-15-fase-7-segunda-pantalla-design.md`](../design/2026-11-15-fase-7-segunda-pantalla-design.md).

## Context and Problem Statement

At the table there is a smart TV with a browser and no cable from the tablet. The players must see their own view (map, initiative, selected sheets) without anything secret, while the DM keeps working on the tablet. The global spec had planned Android's `Presentation` API.

## Considered Options

- **A. A dedicated TV page drawn by the TV itself** (chosen): the app serves a light read-only page on the local network; the page receives the players' view over an open connection and draws the map with Konva in read-only mode; sheets and notes arrive as already-filtered HTML.
- **B. Image captures from the tablet:** less code on the TV, but the tablet would draw the map twice, movement would be choppy and each TV-resolution image would weigh on the wifi. Rejected.
- **Rejected from the start:** the `Presentation` API (needs a cable or a wireless display Android recognises as a second screen); the TV as a Blazor app (Blazor Server does not run on Android); screen mirroring (shows the DM view); a Google Cast receiver app (needs Google registration, HTTPS hosting and internet).

## Decision Outcome

Chosen option: **A**. The TV server is off by default and is turned on from a panel; it only answers under `/tv/<code>/`, where the code is chosen by the user, and it serves only the players' view and the files that view uses. The spec left open whether the push channel is SSE or WebSocket, to be decided by a proof of concept on the real tablet and TV; the implementation uses SSE (`TvEventStream`).

The spec planned Kestrel on desktop and a small custom server on Android. In the code, one minimal HTTP server over `TcpListener` (`src/DmCompanion.Infrastructure/Tv/TvServer.cs`) is used, because ASP.NET Core is not available on Android; it is registered by the Android, desktop and DevHost hosts.

### Consequences

- Good: smooth, sharp movement at TV resolution; works on the home wifi without internet; the players' view is computed in one shared place (Core), so hidden tokens, aliases, health labels and secret blocks are filtered once.
- Good: nothing is installed on the TV.
- Bad: a read-only map renderer and an HTTP server of our own to maintain.
- Bad: on Android the server does not run with the screen off or in the background (no foreground service); the TV reconnects when the app returns.
- Bad: anyone on the wifi who knows the code can see the players' view, which by design carries nothing secret.
