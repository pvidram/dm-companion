# Contributing

This is a personal project that is also a portfolio piece, so this file describes how work is actually done here. Issues and suggestions are welcome; for anything bigger than a small fix, open an issue first.

## Workflow

1. **Design spec** in [`docs/design/`](docs/design/) (written in Spanish): intention, goals, non-goals, options considered, design and test plan.
2. **Plan:** the spec is turned into small tasks before any code is written.
3. **Test-first implementation:** tests for the logic come before or together with it.
4. **Review:** a human reviews every change.
5. **CI:** [`.github/workflows/ci.yml`](.github/workflows/ci.yml) runs on every push to `main` and on pull requests.

**Pull requests** are used for features and large improvements. Small fixes may go straight to `main`; this is the agreed criterion for this repository.

## Commits

[Conventional commits](https://www.conventionalcommits.org/) in English (`feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `test:`; `build:` and `ci:` are also used). Commits are small and atomic: one logical change each, and a refactor is never mixed with a fix.

## Tests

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

CI builds and tests everything, and builds the MAUI app (`src/DmCompanion.App`) for Android in a separate job with the Android workload; the Android app itself is checked manually on a tablet. Infrastructure tests use real temporary folders (copies of `samples/vault-demo`), not file-system mocks. Never run tests against a real vault.

## Code style

The full rules are in [`.claude/rules/`](.claude/rules/). In short:

- `DmCompanion.Core` has no MAUI, Android or Blazor references; `UI` is presentation only; `Screens` references only Core and UI; platform code sits behind interfaces ([`code-style-dotnet.md`](.claude/rules/code-style-dotnet.md)).
- `.cs` and `.razor` files in PascalCase, one type per file; JS and CSS in kebab-case.
- Errors in user content (invalid YAML, broken link) are results, not exceptions. No `async void` outside UI handlers, no `.Result` / `.Wait()`, no silent `catch`.
- JS interop through one service per feature; Markdown rendered as HTML is sanitised ([`security.md`](.claude/rules/security.md)).
- Files under about 300 lines, functions under about 40 ([`code-style-general.md`](.claude/rules/code-style-general.md)).
- Tests: xUnit + AwesomeAssertions, independent of each other ([`testing.md`](.claude/rules/testing.md)).

## AI-assisted development

The project is developed with [Claude Code](https://claude.com/claude-code), following the workflow above: spec, plan, implementation, review. The agent instructions ([`CLAUDE.md`](CLAUDE.md) and [`.claude/rules/`](.claude/rules/), including [`workflow.md`](.claude/rules/workflow.md)) are public on purpose, as they show how the work is done. The agent proposes a plan before non-trivial changes and stays within the requested scope; a human reviews every change and makes the design decisions.

## Architecture decisions

Key decisions and their rationale are in [`docs/adr/`](docs/adr/). A new ADR is written when a decision had real alternatives and would be costly to reverse. An accepted ADR is not edited: if the decision changes, a new ADR supersedes it and the old one is marked as superseded.
