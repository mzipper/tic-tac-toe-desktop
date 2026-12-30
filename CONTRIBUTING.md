# Development guidelines

Start with the [README](README.md), then read the relevant sections of the
[game rules](docs/RULES.md) and [architecture](docs/ARCHITECTURE.md). Keep
changes focused and documentation consistent with the implementation. Do not
introduce paid requirements.

## Setup

The [README](README.md#run-from-source) gives the restore and run commands.
On Windows x64, you can also run `.\scripts\bootstrap.ps1` to download and
verify the pinned SDK into `.tools/dotnet`. The scripts use that local SDK if
present and otherwise use the installed SDK.

Windows x64 is the tested platform. The README documents local macOS app bundle
builds for Apple Silicon and Intel; macOS execution, UI behavior, signing, and
notarization remain unverified. See the [verification record](docs/VERIFICATION.md)
for checks and limits.

## Repository map

| Location | Responsibility |
| --- | --- |
| [`src/TicTacToe.Core`](src/TicTacToe.Core) | Game state, legal moves, winning lines, and computer opponents |
| [`src/TicTacToe.Desktop`](src/TicTacToe.Desktop) | Avalonia UI and match orchestration |
| [`tests/TicTacToe.Tests`](tests/TicTacToe.Tests) | Tests for rules, computer opponents, and match lifecycle |
| [`docs`](docs) | Rules, architecture, and verification |
| [`CHANGELOG.md`](CHANGELOG.md) | Project release notes |
| [`AGENTS.md`](AGENTS.md) | Instructions for AI contributors |
| [`design-preview/index.html`](design-preview/index.html) | Local preview of proposed layouts and setup flows |

## C# conventions

- Use the SDK in `global.json`, nullable reference types, implicit usings, and
  file-scoped namespaces. `.editorconfig` is the formatting source of truth.
- PascalCase for types/public members; camelCase for parameters/locals;
  `_camelCase` for private instance fields; interfaces start with `I`.
- Prefer explicit access modifiers, braces, descriptive names, and small methods.
- Use records/value types for coordinates and small immutable data. Avoid public
  mutable game state. Validate externally supplied values at the boundary.
- Name asynchronous operations with `Async`, propagate cancellation, and await
  tasks. `async void` is reserved for framework-required event signatures.
- Catch exceptions where recovery is possible. Keep diagnostic details in trace
  output and show a useful action to the player. Avoid silently swallowing errors.
- Comments explain intent, constraints, or non-obvious algorithms. Avoid narrating
  straightforward syntax or adding documentation boilerplate to every property.

## Architecture and SOLID

The core cannot reference Avalonia. Views and their event handlers contain only
presentation, focus, sizing, and keyboard behavior. A view model coordinates a
match; the rules remain in the core. Inject external behavior at the composition
root in `App.axaml.cs`. Use small interfaces at genuine replacement/test seams
(`IComputerOpponent`), rather than creating an interface for every class.

Prefer composition. Add abstraction when it removes duplication or isolates a
real dependency. Do not build a generic game engine, dependency-injection
container, networking layer, or interchangeable renderer for anticipated needs.

## Validation

1. Restore pinned dependencies with `--locked-mode`.
2. Run `scripts/verify.ps1` (build, tests, format verification).
3. For UI changes, run the actual app and inspect classic and four-layer modes
   at the default and minimum window sizes. Check keyboard focus and dialogs.
4. For rule/AI changes, add a behavior-focused regression test. For asynchronous
   changes, verify cancellation, late results, and error recovery.

Classic Hard must remain unbeaten against all human replies as either mark.
Cube Hard must never be described as perfect. Never introduce timing assertions
that depend on a particular machine's speed.

## Dependency updates

Use stable free packages. Update versions and both `packages.lock.json` and
`packages.win-x64.lock.json` together. For a deliberate update, restore the
solution and then the desktop project with `'-p:RuntimeIdentifier=win-x64' '-p:PublishSingleFile=true'
--force-evaluate` (the MSBuild property selects its separate publishing lock).
Inspect changes and run verification. Refresh dependency notices when
changing shipped packages. Never commit `.tools`, `.artifacts`, build output,
credentials, or local IDE files.

## Versions and release notes

Set the game version in the desktop project's `<Version>` property. About and
the EXE metadata use that value. Start with `0.1.0` during development and choose
`1.0.0` for the first finished release. Use patch increments for fixes/polish,
minor increments for features, and major increments for a major new generation;
reset the smaller numbers when increasing a larger one. Change versions for new
releases, not every edit or local build.

Draft short, player-facing notes in `CHANGELOG.md`. The owner reviews and approves
the exact entry before it is marked as released. Keep it in the project; do not
embed it in the game or distribute it separately. Local production builds may
be prepared for review while the entry is still a draft.

From the repository folder, run `.\scripts\publish.ps1` to build the portable
Windows x64 executable at `.artifacts/win-x64/TicTacToe.Desktop.exe`. It includes
the .NET runtime and [third-party notices](THIRD-PARTY-NOTICES.md). The script
checks the staged output before replacing the production folder.

Once the owner approves the changelog and exact build, run
`.\scripts\archive-release.ps1` to retain that EXE
under `.artifacts/releases/<embedded-version>/`. It reuses an identical existing
copy and refuses to overwrite a different build with the same version. Keep one
EXE per version, with no date/time folders. These archives are ignored by Git
and are not remote publications; archiving does not approve the changelog.

## Commit messages

Use a short imperative description of the behavior changed. Include validation
and any remaining limitations in a PR description.
