# 2. Synchronisation is delegated to an external tool; the app only surfaces conflicts

- Status: Accepted
- Date: 2026-11-03

Recorded retroactively on 2026-11-30 from the design spec [`2026-11-03-dm-companion-design.md`](../design/2026-11-03-dm-companion-design.md) (sections 2 and 4).

## Context and Problem Statement

The vault must be kept in sync between a PC and a tablet in both directions, and the app must be offline-first with no accounts and no cost. Who implements synchronisation?

## Considered Options

- **An external tool** (Syncthing-Fork on the tablet, or Obsidian Sync); the app does not implement sync.
- **Sync built into the app.** The spec rules it out by requirement ("la app no implementa sync") and does not discuss it further; it would need a server or accounts, against the stated "no cloud, no accounts" goal.

## Decision Outcome

Chosen option: **external synchronisation**, with Syncthing as the reference setup. The app detects `*.sync-conflict-*` files and shows them to the user, who resolves them by hand; they are never merged automatically.

### Consequences

- Good: no sync code, server or accounts in the app; it works on a plain folder.
- Good: works with any tool that syncs folders.
- Bad: conflicts are possible and are resolved by the user, not by the app.
- Bad: the app must write files in a way that is safe while the sync tool reads them (temporary file plus move, see [ADR-0001](0001-vault-as-source-of-truth.md)).
